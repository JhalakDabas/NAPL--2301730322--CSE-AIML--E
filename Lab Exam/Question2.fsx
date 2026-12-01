// (a) 
let applyTwice f x = f (f x)
let result1 = applyTwice (fun x -> x * 3) 5
printfn "applyTwice: %d" result1

// (b) 
let add x y = x + y
let addTen = add 10
let result2 = List.map addTen [1; 2; 3]
printfn "addTen: %A" result2

// (c)
let result3 =
    [1 .. 6]
    |> List.filter (fun x -> x % 2 <> 0)
    |> List.map (fun x -> x * x)
    |> List.sum
printfn "Sum of squares of odds: %d" result3

