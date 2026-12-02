[Home](../../Home.md) / [Specifications](../../Specifications.md) / [Localization](../Localization.md) / Language Selection <!-- wikidown:breadcrumb -->

# Language Selection

Mentors and staff select a preferred language so they can use the app in a language they understand.

## Supported languages

| Language | Culture code |
|---|---|
| English | en-ZA |
| Xitsonga (Shangaan) | ts-ZA |

The language picker offers exactly these languages.

## Auto-detection

On first open, the app matches the device language: a device set to `ts-ZA` displays in Xitsonga; an unsupported device language (e.g. `fr-FR`) falls back to English.

## Manual switching

Once signed in, a language picker lets the user switch at any time. The picker is hidden before sign-in, because the chosen language is saved on the user's account; a visitor who is not signed in sees the device language. Selecting Xitsonga immediately renders all form labels and button text in Xitsonga. The switch is instant on the current screen — e.g. viewing the Enrollment Form and switching to `ts-ZA` updates all visible text, changes the form title from "Enrollment" to "Ngheniso", and leaves no English visible.

## Persistence

The chosen language persists across sessions: closing and reopening the app keeps displaying the saved preference.

## Related pages

- [Localized Forms](/Specifications/Localization/Localized-Forms)
- [Single Language Display](/Specifications/Localization/Single-Language-Display)
