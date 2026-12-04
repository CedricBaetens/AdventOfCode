use itertools::Itertools;

fn main() {
    let input = include_str!("../../inputs/01.txt");
    part1(input);
    part2(input);
}

fn part1(_input: &str) {
    let counts = _input.lines().counts().into_iter().sorted_by_key(|x| x.1);
    println!("{counts:?}")
}

fn part2(_input: &str) {

}
