namespace WebApplication1
open System
open Microsoft.Extensions.Hosting
open Dapper

type HelloService(env:IHostEnvironment)=
    member _.hello (prefix:string)=
        $"{prefix} app:{env.ContentRootPath} {DateTime.Now.ToString()}"

type ProductService()=
    member _.list()=
        task{
        use conn=DB.createConnection()
        return! conn.QueryAsync<DB.Product> "Select * from Products" }
    member _.get id=
        task {
        use conn=DB.createConnection()
        let! result=conn.QueryFirstOrDefaultAsync<DB.Product>("Select * from Products where id=@id",{| id=id |})
        return Option.ofObj result }
    member _.add (input:DB.ProductInputDTO)=
        task {
        use conn=DB.createConnection()
        let! newId=conn.QuerySingleAsync<int64>("INSERT INTO Products (Name,Code,Price) VALUES (@Name,@Code,@Price) returning id", input)
        return DB.makeProduct newId input }
    member _.update (input:DB.Product)=
        task {
        use conn=DB.createConnection()
        return! conn.ExecuteAsync("UPDATE Products SET Name = @Name, Price=@Price, Code=@Code WHERE Id = @Id", input) }
