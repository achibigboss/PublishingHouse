create procedure sp_CountryInsert
@Name nvarchar(50),
@CountryId int output 
as
begin
	set nocount on;

	insert into Country (Name) values (@Name)

	set @CountryId = SCOPE_IDENTITY();
	return 0;
end