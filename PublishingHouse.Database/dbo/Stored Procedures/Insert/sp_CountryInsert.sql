create procedure sp_CountryInsert
@Name nvarchar(50),
@Id int output 
as
begin
	set nocount on;

	insert into Country (Name) values (@Name)

	set @CId = SCOPE_IDENTITY();
	return 0;
end