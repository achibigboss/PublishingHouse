create procedure sp_SeedDatabase
as
begin
    set nocount on;

    declare @Country1Id int, @Country2Id int, @Country3Id int, @Country4Id int, @Country5Id int;
    declare @GenderM int, @GenderF int;
    declare @ProductTypeBook int, @ProductTypeArticle int, @ProductTypeResource int;
    declare @Publisher1Id int, @Publisher2Id int, @Publisher3Id int, @Publisher4Id int, @Publisher5Id int;
    declare @City1Id int, @City2Id int, @City3Id int, @City4Id int, @City5Id int;
    declare @Author1Id int, @Author2Id int, @Author3Id int, @Author4Id int, @Author5Id int;
    declare @Product1Id int, @Product2Id int, @Product3Id int, @Product4Id int, @Product5Id int;

    -- Country (5 rows). Id 2 (USA) is deliberately left unreferenced by anything below,
    -- so it can always be deleted cleanly.
    insert into Country (Name) values ('Georgia')
    set @Country1Id = scope_identity();
    insert into Country (Name) values ('USA')
    set @Country2Id = scope_identity();
    insert into Country (Name) values ('UK')
    set @Country3Id = scope_identity();
    insert into Country (Name) values ('Germany')
    set @Country4Id = scope_identity();
    insert into Country (Name) values ('France')
    set @Country5Id = scope_identity();

    -- Gender. Only 2 valid values exist (check constraint 'M'/'F').
    -- Id 2 (F) is deliberately left unreferenced by any Author, so it can always be deleted cleanly.
    -- All seeded authors use GenderId 1 (M) for this reason.
    insert into Gender (GenderType) values ('M')
    set @GenderM = scope_identity();
    insert into Gender (GenderType) values ('F')
    set @GenderF = scope_identity();

    -- ProductType. Only 3 categories exist per spec.
    -- Id 2 (Article) is deliberately left unreferenced by any Product, so it can always be deleted cleanly.
    -- All seeded products use Book or Electronic Resource for this reason.
    insert into ProductType (Name) values ('Book')
    set @ProductTypeBook = scope_identity();
    insert into ProductType (Name) values ('Article')
    set @ProductTypeArticle = scope_identity();
    insert into ProductType (Name) values ('Electronic Resource')
    set @ProductTypeResource = scope_identity();

    -- Publisher (5 rows). Id 2 is deliberately left unreferenced by any Product.
    insert into Publisher (Name, IsActive) values ('Test Publisher', 1)
    set @Publisher1Id = scope_identity();
    insert into Publisher (Name, IsActive) values ('Second Publisher', 1)
    set @Publisher2Id = scope_identity();
    insert into Publisher (Name, IsActive) values ('Third Publisher', 1)
    set @Publisher3Id = scope_identity();
    insert into Publisher (Name, IsActive) values ('Fourth Publisher', 1)
    set @Publisher4Id = scope_identity();
    insert into Publisher (Name, IsActive) values ('Fifth Publisher', 1)
    set @Publisher5Id = scope_identity();

    -- City (5 rows). Id 2 (Batumi) is deliberately left unreferenced by any Author.
    -- Cities 3/4/5 use Country 3/4/5 (never Country 2), keeping Country 2 free too.
    insert into City (CountryId, Name) values (@Country1Id, 'Tbilisi')
    set @City1Id = scope_identity();
    insert into City (CountryId, Name) values (@Country1Id, 'Batumi')
    set @City2Id = scope_identity();
    insert into City (CountryId, Name) values (@Country3Id, 'London')
    set @City3Id = scope_identity();
    insert into City (CountryId, Name) values (@Country4Id, 'Berlin')
    set @City4Id = scope_identity();
    insert into City (CountryId, Name) values (@Country5Id, 'Paris')
    set @City5Id = scope_identity();

    -- Author (5 rows). Id 2 (Jane Doe) is deliberately left unreferenced by any AuthorProduct row.
    -- All authors use GenderId 1, and City/Country 1/3/4/5 (never City 2 or Country 2).
    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('Test', 'Author', @GenderM, '01950024946', '1980-01-01', @City1Id, @Country1Id, '555000001', 'author1@test.com', 1)
    set @Author1Id = scope_identity();
    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('Jane', 'Doe', @GenderM, '55566677788', '1990-11-20', @City3Id, @Country3Id, '555000002', 'jane@test.com', 1)
    set @Author2Id = scope_identity();
    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('John', 'Smith', @GenderM, '11122233344', '1975-05-15', @City4Id, @Country4Id, '555000003', 'john@test.com', 1)
    set @Author3Id = scope_identity();
    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('Mary', 'Johnson', @GenderM, '22233344455', '1988-03-22', @City5Id, @Country5Id, '555000004', 'mary@test.com', 1)
    set @Author4Id = scope_identity();
    insert into Author (FirstName, LastName, GenderId, IdNumber, BirthDay, CityId, CountryId, PhoneNumber, Email, IsActive)
    values ('Nino', 'Beridze', @GenderM, '33344455566', '1992-07-09', @City1Id, @Country1Id, '555000005', 'nino@test.com', 1)
    set @Author5Id = scope_identity();

    -- Product (5 rows). Id 2 is deliberately left unreferenced by any AuthorProduct row.
    -- All products use ProductType Book/Resource (never Article), and Publisher 1/3/4/5 (never Publisher 2).
    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Test Book', replicate('a', 101), @ProductTypeBook, '1234567890123', getdate(), @Publisher1Id, 300, 'Test Address 1', 1)
    set @Product1Id = scope_identity();
    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Test E-Resource', replicate('a', 101), @ProductTypeResource, '1234567890124', getdate(), @Publisher3Id, null, 'http://test-resource.com', 1)
    set @Product2Id = scope_identity();
    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Second Test Book', replicate('a', 101), @ProductTypeBook, '1234567890125', getdate(), @Publisher3Id, 450, 'Test Address 2', 1)
    set @Product3Id = scope_identity();
    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Second Test E-Resource', replicate('a', 101), @ProductTypeResource, '1234567890126', getdate(), @Publisher4Id, null, 'http://test-resource2.com', 1)
    set @Product4Id = scope_identity();
    insert into Product (ProductName, Annotation, ProductTypeId, Isbn, ReleaseDate, PublisherId, PageCount, Address, IsActive)
    values ('Third Test Book', replicate('a', 101), @ProductTypeBook, '1234567890127', getdate(), @Publisher5Id, 200, 'Test Address 3', 1)
    set @Product5Id = scope_identity();

    -- AuthorProduct links. Deliberately never reference Author 2 or Product 2,
    -- so both stay free of dependents for delete tests.
    insert into AuthorProduct (AuthorId, ProductId) values (@Author1Id, @Product1Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author1Id, @Product3Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author3Id, @Product3Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author3Id, @Product4Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author4Id, @Product5Id)
    insert into AuthorProduct (AuthorId, ProductId) values (@Author5Id, @Product4Id)
end