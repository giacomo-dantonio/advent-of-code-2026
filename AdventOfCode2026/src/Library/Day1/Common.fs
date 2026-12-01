namespace Library.Day1

module Common =
    open Utils

    let solve (ascending: bool) (input: string) =
        input.Split('\n')
        |> Array.map toInt
        |> Seq.where (fun x -> x.IsSome)
        |> Seq.map(fun x -> x.Value)
        |> Seq.countBy id
        |> (if ascending then Seq.sortBy else Seq.sortByDescending) snd
        |> Seq.map fst
        |> Seq.take 3
        |> Seq.fold (fun acc curr -> acc * curr) 1
