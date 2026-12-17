[Home](../Home.md) / [Specifications](../Specifications.md) / Garden Location Mapping <!-- wikidown:breadcrumb -->

# Garden Location Mapping

Tree mentors document garden locations and existing resources so the program can track garden sites and plan tree distribution. This is a high-priority workflow carried out on mobile devices with GPS.

Mapping is done at the grower's garden site by a mentor with an approved enrollment on file.

## Completing a mapping

Opening a mapping for a grower (for example, Mary Nkuna) auto-fills their information from the enrollment. The mentor then records:

- **GPS coordinates**, captured on the device.
- **Water availability** — whether there is water in the plot and whether a water catchment system (e.g. Jojo tank) exists.
- **Existing trees**, counted by category: existing trees/productive plants, indigenous trees, and fruit and nut trees (for example, 5, 2 and 3 respectively).
- **Site questions** — is there space for more trees, is the property fenced, and are resources like compost or mulch available.

The saved mapping is linked to the grower's enrollment.

### Capturing the GPS location

On a saved grower record, a mentor at the garden taps **Capture location**. The device asks for location permission and then reads the latitude, longitude, and reported accuracy. When the grower form has no unsaved edits, the new location is saved immediately. The grower record shows the saved location, the date and time it was saved, and who saved it. If the grower form has unsaved edits, the new location is shown as pending until the mentor selects **Save**, which saves the location and the other edits together. Selecting **Cancel** discards the pending location.

Capturing the location again replaces the current pin when the first reading was wrong or needs updating. If permission is denied, the device cannot provide a location, or the request times out, the page explains what happened and leaves the existing location unchanged.

## Placing or adjusting a pin on the map

On a saved grower record, open **Garden Location**. The map centers on the saved pin and displays a circle when a GPS reading reported accuracy. If there is no saved pin, the map opens in the configured project area.

To change where an empty map opens, set both `GardenMap:DefaultCenter:Latitude` and `GardenMap:DefaultCenter:Longitude` in the deployment settings. Use decimal degrees with a decimal point. If either value is missing or invalid, the map uses the existing project center at −24.5271, 31.1367.

Once the background map loads, select **Place or adjust pin**, then tap the map or drag the tree marker. You can also pan the map and use **Place pin at map center**. If the background map is unavailable, you can still use **Capture location**. The pin saves immediately if the grower form has no unsaved edits. If you have unsaved edits, select **Save** to save the pin and the edits together, or **Cancel** to discard them.

**How it was set** identifies a GPS capture, a GPS capture adjusted on the map, or a manually set location. Manually set locations include pins placed by hand and locations entered as coordinates. A pin moved or placed by hand has no reported GPS accuracy at its new position. Select **Capture location** again to record a fresh GPS reading.

### Entering coordinates

On a saved grower record, select **Enter coordinates** under **Garden Location**. Enter a latitude between −90 and 90 and a longitude between −180 and 180 in decimal degrees. Use negative values for south or west. You can paste each value into its field and use a decimal point or comma.

Select **Apply coordinates** to add or replace the location. If the grower form has unsaved edits, select **Save** to save the coordinates with those edits. Coordinate entry also works if the background map is unavailable.

### Deleting a location

If you have permission to edit the grower record, select **Delete garden location** and confirm. The location and its capture details are removed immediately. Any pending location change is discarded, and other unsaved grower edits stay on the form.

## Linking to an existing enrollment

When starting a new mapping, the mentor can search existing enrollments by name (e.g. "Mary" finds "Mary Nkuna" but not "Grace Sithole"). Selecting a result auto-fills the grower name, house number, and village from the enrollment — for Mary Nkuna, that would be house number 42 in Orpen Gate Village.

## Viewing gardens on the map

Open **Garden map** from **Grower** to see growers with saved garden locations. Use the village and cohort filters to narrow the list. The map and table show 25 gardens per page by default. Use Records per page to choose 25, 50, 100, 500, 1,000, or All matching gardens. Use the page controls to see more results. Changing a filter or the page size returns you to the first page. Mentors see their assigned growers. Educators, project managers, and administrators with access to Grower can see locations across villages.

Select a pin to see the grower's name and open their record. If growers share the same saved coordinates, the popup links to each of their records. When the device reported GPS accuracy, the circle around the selected pin shows the estimated accuracy in metres. Growers without a saved location are omitted. If the background map cannot load, use the grower links below it.

Use **Full screen** for a larger map on a tablet. The mapped gardens table shows when each pin was captured in your local time, who captured it, and the reported accuracy. Select **Show on map** to jump to that grower's pin.

The background map uses OpenStreetMap and needs an internet connection to load new areas.

The CUBOT TAB KingKong 2 is the reference tablet for the Garden Map. See the hardware specifications and Android Studio emulator setup. [Field Tablet](../Project/Field-Tablet.md)

## Related pages

- [Grower Enrollment](/Specifications/Grower-Enrollment)
