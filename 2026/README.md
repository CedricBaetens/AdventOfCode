# Advent of Code 2026

Each day is a separate Rust binary. From this directory, paste your Day 1 input
into `inputs/01.txt`, write your code in `src/bin/day01.rs`, and run:

```sh
cargo run --bin day01
```

Keep each day in one file. Use `main` to load the input and print results.
Put the puzzle logic in `part1` and `part2`. When implementing a part, give
it the return type its answer needs and print that value in `main`.
If both parts need the same parsing, add a local `parse` function and call it
once in `main`.

Put example tests in a `#[cfg(test)] mod tests` block at the bottom of the
day's file. Run just that day's tests with `cargo test --bin day01`.

For Day 2, copy `src/bin/day01.rs` to `src/bin/day02.rs`, paste your input
into `inputs/02.txt`, and change the input path in the new binary to match.
Run `cargo run --bin day02`. Cargo discovers each new day automatically.
