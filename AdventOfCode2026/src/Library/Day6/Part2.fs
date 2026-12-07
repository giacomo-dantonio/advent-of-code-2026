namespace Library.Day6

module Part2 =
    let getCoordinateSystem (input: string) (coordinates: (int * int * int) array): int * int =
        let distances = Common.computeCornerDistances input
        let length =
            (distances
            |> Seq.map (fun arr -> Array.get arr 0)
            |> Seq.max) / 2
        
        let ids =
            coordinates
            |> Array.map (fun (id, _, _) -> id)

        let expected =
            coordinates
            |> Seq.map (fun (_, x, y) -> x + y, x - y + length)

        let x =
            ids
            |> Seq.map (Array.get distances)

        0, 0

    let getNodeCoordinates (input: string) (coordinates: (int * int * int) array) (id: int): int * int =
        0, 0

    let solve (input: string): int * int =
        0, 0
