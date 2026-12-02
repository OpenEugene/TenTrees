[Home](../Home.md) / [Specifications](../Specifications.md) / Village Data Management <!-- wikidown:breadcrumb -->

# Village Data Management

Data is organized by village so each village sees only its own data while authorized users see all. This is a high-priority, multi-tenant concern: the village is the boundary that keeps one community's records separate from another's.

## Village scoping

- A mentor assigned to a village sees only that village's growers in the grower list — never another village's. For example, mentor Bondi, assigned to Orpen Gate Village, sees Orpen Gate Village growers and none from Londelozzi.
- Village data is fully isolated: if Orpen Gate Village has 50 growers and Londelozzi has 30, a mentor from Londelozzi sees exactly those 30, with nothing visible from Orpen Gate Village.
- Users with village management permissions get a village filter dropdown with an "All Villages" option; selecting "All Villages" shows growers from every village, and selecting a specific village (such as Orpen Gate Village) narrows the list to it.

## Adding a village

A user with village edit permissions can add a new village (for example, Londelozzi) from village management, set its contact information, and the village becomes available for mentor assignment.

## Cohort and mentor filtering in the grower list

Cohorts are village-scoped groupings of growers. When an authorized user selects a village in the grower list, a cohort filter dropdown appears listing that village's cohorts (for example, "Orpen Gate Village 2023" and "Orpen Gate Village 2024" for Orpen Gate Village); selecting one filters the list to that cohort's members only, and growers from other cohorts do not appear. A mentor filter follows the cohort filter: it lists the mentors assigned to the selected cohort — or, when the cohort has none assigned directly, the mentors of the growers shown — and choosing one shows only that mentor's growers. Mentors are listed by their display name, in name order. The village, cohort and mentor choices are kept in the page address, so a filtered list survives a refresh and can be bookmarked or shared. Full cohort lifecycle, assignment, and tag behaviour is documented in [Cohort Management](/Specifications/Cohort-Management).

## Grower list order

The grower list is sorted by surname, A to Z, after any filters are applied. A grower's name is kept as a single field, so the last word of the name is treated as the surname, and growers with the same surname are ordered by the rest of the name. A nickname in brackets, such as "(Xoni)", is ignored. Names that hold extra words after the surname, such as a crèche name, sort by that last word, so entering names as first names followed by surname keeps the order right.

**Sort by** above the list changes the order: surname Z to A, first name, village, status (Active, then Inactive, then Exited), or exit date with the most recent exits first and growers who have not exited last. Each of these falls back to surname order. The choice is kept in the page address with the filters, so it survives a refresh and returning from a grower's record.

## Related pages

- [Mentor Management](/Specifications/Mentor-Management) — village assignment of mentors.
- [Role-Based Data Visibility](/Specifications/Role-Based-Data-Visibility)
