type: fix

`Min` and `Max` now accept nullable candidates (`params T?[]` and `IEnumerable<T?>`), so passing a `string?` variable or a `List<string?>` no longer produces nullable warnings; `null` candidates were already ignored.
