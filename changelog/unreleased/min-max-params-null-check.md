type: internal

The `params` overloads of `Min` and `Max` now check `value` for `null` themselves instead of relying on the two-value overload they call. The exception thrown is unchanged.
