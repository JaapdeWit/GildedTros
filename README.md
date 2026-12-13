# Gilded Tros Refactoring Kata

This Kata is based on the Gilded Rose Kata, originally created by Terry Hughes (http://twitter.com/TerryHughes). It is already on GitHub [here](https://github.com/NotMyself/GildedRose). See also [Bobby Johnson's description of the kata](http://iamnotmyself.com/2011/02/13/refactor-this-the-gilded-rose-kata/) and [this version with multiple languages](https://github.com/emilybache/GildedRose-Refactoring-Kata).
It was slightly rebranded by Axxes IT Consultancy, and renamed to Gilded Tros (with a wink to a local bar near the Axxes HQ ;)).

## Running

```shell
dotnet run --project CSharp/GildedTros.ConsoleApp              # simulates 30 days (same output as before)
dotnet run --project CSharp/GildedTros.ConsoleApp -- --days 10  # or --days=10
dotnet test CSharp/GildedTros.sln
```

`--days N` sets the number of days to simulate (a whole number >= 0; day 0 is the initial state). Without arguments the app simulates 30 days. Invalid input (non-number, negative, missing value, unknown argument) prints usage on stderr and exits with code 1.

## How to use this Kata

The simplest way is to just clone the code and start hacking away improving the design. 
Instructions can be found in the GildedTrosRequirements document.


Have fun and good luck!