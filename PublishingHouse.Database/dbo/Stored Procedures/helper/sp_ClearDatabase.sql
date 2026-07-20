create procedure sp_ClearDatabase
as
begin
    set nocount on;
    -- junction table 
    delete from AuthorProduct
    -- tables that reference others
    delete from Product
    delete from Author
    delete from City
    -- base / reference tables
    delete from Publisher
    delete from ProductType
    delete from Gender
    delete from Country
    -- reset identity columns
    dbcc checkident ('Product', reseed, 0)
    dbcc checkident ('Author', reseed, 0)
    dbcc checkident ('City', reseed, 0)
    dbcc checkident ('Publisher', reseed, 0)
    dbcc checkident ('ProductType', reseed, 0)
    dbcc checkident ('Gender', reseed, 0)
    dbcc checkident ('Country', reseed, 0)
end