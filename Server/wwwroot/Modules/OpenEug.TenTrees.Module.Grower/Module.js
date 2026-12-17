/* Grower module browser integrations. */
var OpenEug = OpenEug || {};

OpenEug.TenTrees = OpenEug.TenTrees || {};

OpenEug.TenTrees.Grower = {
    captureLocation: function () {
        return new Promise(function (resolve) {
            if (!navigator.geolocation) {
                resolve({ success: false, errorCode: "unsupported" });
                return;
            }

            navigator.geolocation.getCurrentPosition(
                function (position) {
                    resolve({
                        success: true,
                        latitude: position.coords.latitude,
                        longitude: position.coords.longitude,
                        accuracy: position.coords.accuracy
                    });
                },
                function (error) {
                    var errorCode = "unknown";
                    if (error.code === error.PERMISSION_DENIED) errorCode = "permission-denied";
                    if (error.code === error.POSITION_UNAVAILABLE) errorCode = "unavailable";
                    if (error.code === error.TIMEOUT) errorCode = "timeout";
                    resolve({ success: false, errorCode: errorCode });
                },
                {
                    enableHighAccuracy: true,
                    timeout: 20000,
                    maximumAge: 0
                });
        });
    }
};

(function (grower) {
    const maps = new WeakMap();

    grower.removeGardenMap = function (element) {
        const state = maps.get(element);
        if (state) {
            state.observer.disconnect();
            state.map.remove();
            maps.delete(element);
        }
    };

    grower.focusGardenPin = function (element, growerId) {
        const state = maps.get(element);
        const marker = state?.markers.get(growerId);
        if (!marker) return;

        element.scrollIntoView({ block: "start" });
        state.map.setView(marker.getLatLng(), Math.max(state.map.getZoom(), 15), { animate: false });
        marker.openPopup();
        marker.getElement()?.focus({ preventScroll: true });
    };

    grower.getGardenMapCenter = function (element) {
        const state = maps.get(element);
        if (!state?.placementActive) return null;

        const center = state.map.getCenter();
        return { latitude: center.lat, longitude: center.wrap().lng };
    };

    grower.setGardenPinPlacement = function (element, enabled) {
        maps.get(element)?.setPlacement(enabled);
    };

    function addFullscreenControl(map, element, labels) {
        const control = L.control({ position: "topright" });
        const listeners = new AbortController();
        const options = { signal: listeners.signal };
        let expanded = false;

        control.onAdd = function () {
            const container = L.DomUtil.create("div", "leaflet-bar");
            const button = L.DomUtil.create("button", "garden-map-fullscreen-button", container);
            button.type = "button";
            L.DomEvent.disableClickPropagation(container);

            function sync() {
                const full = document.fullscreenElement === element || expanded;
                button.textContent = full ? labels.exitFullScreen : labels.fullScreen;
                button.setAttribute("aria-pressed", String(full));
                requestAnimationFrame(() => {
                    if (maps.has(element)) map.invalidateSize({ pan: false });
                });
            }

            function setExpanded(value) {
                expanded = value;
                element.classList.toggle("garden-map-expanded", value);
                if (value) element.scrollIntoView({ block: "start" });
                sync();
            }

            button.addEventListener("click", async function () {
                if (document.fullscreenElement === element) {
                    await document.exitFullscreen();
                } else if (expanded) {
                    setExpanded(false);
                } else {
                    try {
                        if (element.requestFullscreen) {
                            await element.requestFullscreen();
                            return;
                        }
                    } catch {
                        // Embedded browsers may reject the Fullscreen API.
                    }
                    if (maps.has(element)) setExpanded(true);
                }
            }, options);
            document.addEventListener("fullscreenchange", sync, options);
            element.addEventListener("keydown", event => {
                if (event.key === "Escape" && expanded) setExpanded(false);
            }, options);
            sync();
            return container;
        };
        control.onRemove = function () {
            listeners.abort();
            element.classList.remove("garden-map-expanded");
            if (document.fullscreenElement === element) document.exitFullscreen().catch(() => {});
        };
        control.addTo(map);
    }

    grower.showGardenMap = function (element, tileStatus, pins, tileUrl, attribution,
        openRecord, tilesUnavailable, accuracyLabel, zoomIn, zoomOut, controls, editor, placementEnabled, defaultCenter) {
        grower.removeGardenMap(element);
        tileStatus.textContent = "";

        if (!element.isConnected || (!pins.length && !editor)) return;
        if (!window.L) throw new Error("Leaflet is unavailable.");

        const map = L.map(element, { zoomControl: false });
        const observer = new MutationObserver(function () {
            if (!element.isConnected) grower.removeGardenMap(element);
        });
        observer.observe(document.body, { childList: true, subtree: true });
        const markers = new Map();
        let tilesReady = false;
        let placementRequested = false;
        const state = {
            map, observer, markers, placementActive: false,
            setPlacement(enabled) {
                placementRequested = enabled;
                state.placementActive = enabled && tilesReady;
                element.classList.toggle("garden-map-placing", state.placementActive);
                for (const marker of markers.values()) {
                    if (state.placementActive) marker.dragging.enable();
                    else marker.dragging.disable();
                }
            }
        };
        maps.set(element, state);

        try {
            L.control.zoom({ zoomInTitle: zoomIn, zoomOutTitle: zoomOut }).addTo(map);
            if (controls) addFullscreenControl(map, element, controls);
            const placePin = position => {
                if (state.placementActive) {
                    editor.invokeMethodAsync("PlacePinAsync", position.lat, position.wrap().lng)
                        .catch(error => console.warn("Could not place the garden pin", error));
                }
            };
            if (editor) map.on("click", event => placePin(event.latlng));

            function setTilesReady(ready) {
                if (tilesReady === ready) return;
                tilesReady = ready;
                if (editor) {
                    state.setPlacement(placementRequested);
                    editor.invokeMethodAsync("SetTilesAvailabilityAsync", ready)
                        .catch(error => console.warn("Could not update garden map tile availability", error));
                }
            }

            if (tileUrl) {
                const attributionNode = document.createElement("span");
                if (tileUrl === "https://tile.openstreetmap.org/{z}/{x}/{y}.png") {
                    const link = document.createElement("a");
                    link.href = "https://www.openstreetmap.org/copyright";
                    link.textContent = attribution;
                    attributionNode.append(link);
                } else {
                    attributionNode.textContent = attribution;
                }
                let tileFailed = false;
                L.tileLayer(tileUrl, { maxZoom: 19, attribution: attributionNode.innerHTML })
                    .on("loading", function () {
                        tileFailed = false;
                        setTilesReady(false);
                    })
                    .on("tileerror", function () {
                        tileFailed = true;
                        tileStatus.textContent = tilesUnavailable;
                        setTilesReady(false);
                    })
                    .on("load", function () {
                        if (!tileFailed) tileStatus.textContent = "";
                        setTilesReady(!tileFailed);
                    })
                    .addTo(map);
            } else {
                tileStatus.textContent = tilesUnavailable;
            }

            const bounds = L.latLngBounds([]);
            const treeIcon = L.divIcon({
                className: "garden-map-tree-marker",
                html: '<span aria-hidden="true"></span>',
                iconSize: [44, 44],
                iconAnchor: [22, 39],
                popupAnchor: [0, -35]
            });
            const pinsByPosition = new Map();
            for (const pin of pins) {
                const key = `${pin.latitude},${pin.longitude}`;
                if (!pinsByPosition.has(key)) pinsByPosition.set(key, []);
                pinsByPosition.get(key).push(pin);
            }

            for (const pin of pins) {
                const position = [pin.latitude, pin.longitude];
                bounds.extend(position);

                const popup = document.createElement("div");
                const name = document.createElement("strong");
                name.textContent = pin.growerName;
                popup.append(name);

                const hasAccuracy = Number.isFinite(pin.accuracyMeters) && pin.accuracyMeters > 0;
                if (hasAccuracy) {
                    const accuracy = document.createElement("p");
                    accuracy.textContent = accuracyLabel.replace("{0}", Math.round(pin.accuracyMeters));
                    popup.append(accuracy);
                }

                if (pin.url) {
                    const link = document.createElement("a");
                    link.href = pin.url;
                    link.className = "garden-map-record-link";
                    link.textContent = openRecord;
                    popup.append(link);
                }

                // Markers that share a GPS fix sit on top of each other.
                // Keep all their records reachable from the visible marker.
                const colocatedPins = pinsByPosition.get(`${pin.latitude},${pin.longitude}`);
                for (const otherPin of colocatedPins) {
                    if (otherPin === pin) continue;

                    const otherLink = document.createElement("a");
                    otherLink.href = otherPin.url;
                    otherLink.className = "garden-map-record-link";
                    otherLink.textContent = otherPin.growerName;
                    popup.append(otherLink);
                }

                const marker = L.marker(position, { icon: treeIcon, title: pin.growerName })
                    .bindPopup(popup)
                    .on("add", function () {
                        this.getElement().setAttribute("aria-label", pin.growerName);
                    })
                    .addTo(map);
                markers.set(pin.growerId, marker);
                if (editor) {
                    marker.on("dragend", function () {
                        const newPosition = marker.getLatLng();
                        marker.setLatLng(position);
                        placePin(newPosition);
                    });
                }
                if (hasAccuracy) {
                    let accuracyCircle;
                    const showAccuracy = function () {
                        accuracyCircle = L.circle(position, { radius: pin.accuracyMeters, interactive: false }).addTo(map);
                    };
                    if (editor) {
                        showAccuracy();
                    } else {
                        marker.on("popupopen", showAccuracy);
                        marker.on("popupclose", () => accuracyCircle?.remove());
                    }
                }
            }
            if (editor) {
                map.setView(pins.length ? [pins[0].latitude, pins[0].longitude] : defaultCenter, pins.length ? 17 : 11);
                state.setPlacement(placementEnabled);
            } else {
                map.fitBounds(bounds, { padding: [28, 28], maxZoom: 15 });
            }
        } catch (error) {
            grower.removeGardenMap(element);
            throw error;
        }
    };
})(OpenEug.TenTrees.Grower);
