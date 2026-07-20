create procedure sp_SeedDatabase
as
begin
    set nocount on;

    declare @CountryId int;
    declare @GenderM int;
    declare @GenderF int;
    declare @ProductTypeBook int;
    declare @ProductTypeArticle int;
    declare @PublisherId int;
    declare @CityId int;
    declare @Author1Id int;
    declare @Author2Id int;
    declare @Product1Id int;
    declare @Product2Id int;

    insert into Country (Name) values ('Georgia')
    set @CountryId = scope_identity();

    insert into Gender (GenderType) values ('M')
    set @GenderM = scope_identity();
    insert into Gender (GenderType) values ('F')
    set @GenderF = scope_identity();

    insert into ProductType (Name) values ('Book')
    set @ProductTypeBook = scope_identity();
    insert into ProductType (Name) values ('Article')
    set @ProductTypeArticle = scope_identity();
    insert into ProductType (Name) values ('Electronic Resource')

    insert into Publisher (Name, IsActive) values ('Test Publisher', 1)
    set @PublisherId = scope_identity();

    insert into City (CountryId, Name) values (@CountryId, 'Tbilisi')
    set @CityId = scope_identity();

    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('Test', 'Author', @GenderM, '01950024946', '1980-01-01', @CityId, @CountryId, '555000001', 'author1@test.com', 1)
    set @Author1Id = scope_identity();

    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('Jane', 'Doe', @GenderF, '55566677788', '1990-11-20', @CityId, @CountryId, '555000002', 'jane@test.com', 1)
    set @Author2Id = scope_identity();

    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Test Book', replicate('a', 101), @ProductTypeBook, '1234567890123', getdate(), @PublisherId, 300, 'Test Address', 1)
    set @Product1Id = scope_identity();

    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Test Article', replicate('a', 101), @ProductTypeArticle, '1234567890124', getdate(), @PublisherId, null, 'http://test.com', 1)
    set @Product2Id = scope_identity();

    insert into AuthorProduct (AuthorId, ProductId) values (@Author1Id, @Product1Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author2Id, @Product1Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author2Id, @Product2Id)
end