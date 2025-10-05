# Bank Accounts Threaded Transfer 

## Overview

This program demonstrates safe concurrent operations on shared bank account data using threads and mutexes (locks).
Each thread performs random money transfers between accounts. The total sum of all balances is checked to ensure correctness.

## Synchronization Rules

- **Each account has its own lock** (`object _lock` in `Account`).
- **Transfers**: Lock both involved accounts in order of their IDs to avoid deadlocks.
- **Invariant**: The sum of all account balances must remain constant.

## Invariants

- The total sum of all balances is always equal to the initial sum.

## Performance Testing

- Vary `numThreads` and `operationsPerThread` in `Program.cs` to test performance.
- On a modern quad-core CPU, 8 threads with 10 accounts and 1000 operations per thread completes in under a second.
- Increasing the number of accounts or threads increases contention and may affect performance.

## How to Run

1. Build and run the solution in Visual Studio 2022.
2. Adjust parameters in `Program.cs` as needed.

## Example Output
