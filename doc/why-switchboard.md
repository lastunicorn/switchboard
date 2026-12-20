# "Switchboard" Name Explained

A telephone switchboard connected calls by hand. A caller asked the operator for a line by its name, and the operator plugged a cord into that line's jack, one of many on the board, to connect the call.

The library does the same with plug-ins:

| Telephone switchboard                   | Switchboard                                                               |
| --------------------------------------- | ------------------------------------------------------------------------- |
| The board, with a jack for each line    | The plug-ins found in a directory, each under its name                    |
| A line's name                           | A plug-in's name, given by its `[Plugin("name")]` attribute, or its class |
| A caller asking for a line by its name  | Code calling `PluginFactory<T>.Create(name)`                              |
| The operator connecting the call        | The factory creating the plug-in with that name                           |

The name also fits the word "plug-in" literally: the operator's work was plugging cords into the board.

