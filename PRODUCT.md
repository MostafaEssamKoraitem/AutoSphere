# Workshop operations, inventory custody and billing controls

SQL is authoritative. Use composite branch keys, a unique operation key and atomic conditional stock updates. Re-read availability inside the transaction. Never rely on the preview for actual reservation. Test two real SQL sessions competing for the last unit.

## Design reference

https://learn.microsoft.com/en-us/dynamics365/field-service/work-with-schedule-board

AS16–AS17 • Capacity is a planning comparison only. Validate the scenario against the milestone gate before making capability claims.

## Current scope

The sample demonstrates a single pure policy. Persistence, identity, external integrations and the release gates remain planned. See [milestones](MILESTONES.md).
