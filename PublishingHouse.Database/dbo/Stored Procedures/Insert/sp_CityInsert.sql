create procedure sp_CityInsert
@CountryId int,
@Name nvarchar(50),
@Id int output
as
begin
	set nocount on;

	insert into City (CountryId,Name) values (@CountryId,@Name)

	set @Id = SCOPE_IDENTITY();
	return 0;
end