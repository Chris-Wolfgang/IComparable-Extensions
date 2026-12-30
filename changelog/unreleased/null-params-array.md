type: fix

A lone trailing `null` argument to `Min`, `Max` or `NearestTo` (which C# binds to the `params` array itself) is now treated as no further candidates instead of throwing `ArgumentNullException`.
