module Domain = 
    type OrderId = private OrderId of string

    module OrderId = 
        // Define a "smart constructor" for OrderId
        // string -> OrderId
        let create str = 
            if String.IsNullOrEmpty(str) then
                // use exceptions rather than Results for now
                failwith "OrderId must not be null or empty"
            elif str.Length > 50 then
                failwith "OrderId must not be more than 50 chars"
            else
                OrderId str
        
        // Extract the intter value from an OrderId
        // OrderIdd -> string
        let value (OrderId str) = 
            str
