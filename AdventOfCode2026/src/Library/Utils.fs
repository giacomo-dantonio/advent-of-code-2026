module Utils

open System

let toInt (test: string): int option =
    let mutable result = 0
    if Int32.TryParse(test, &result) then
        Some result
    else
        None

module Seq = 
  let repeat items = 
    seq { while true do yield! items }
