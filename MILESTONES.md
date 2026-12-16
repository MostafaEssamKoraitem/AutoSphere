# Workshop operations, inventory custody and billing controls

M1 and M2 cover v0.1. M3 to M5 are v0.2 targets. Sprint IDs are ordering labels. Estimates are provisional. All product work remains planned.

## M1 • AS01–AS07 • Identity to approval

Exit evidence — Cross-branch reads denied and a stale estimate cannot be approved.

## M2 • AS08–AS15 • Stock to invoice

Exit evidence — One winner for the last part. Replaying the order cannot duplicate its invoice.

## M3 • AS16–AS17 • Capacity

Exit evidence — Overlapping assignments rejected and work time reconciled.

## M4 • AS18–AS19 • Custody and warranty

Exit evidence — Partial receipt conserved and payer amounts equal the estimate.

## M5 • AS20–AS21 • Settlement

Exit evidence — No excess credit under concurrency. Reconcile a million synthetic events.

## Release review

SQL is authoritative. Use composite branch keys, a unique operation key and atomic conditional stock updates. Re-read availability inside the transaction. Never rely on the preview for actual reservation. Test two real SQL sessions competing for the last unit.

Record dataset, hardware, concurrency, p50/p95, SQL reads and failed requests. Repeat three times with identical fixtures. Investigate any p95 regression above 15% before promotion. Include a restore rehearsal, owner and stop condition. Separate synthetic evidence from live results.

See [task contracts](BACKLOG.md) and [evidence](TRACKER.md).
