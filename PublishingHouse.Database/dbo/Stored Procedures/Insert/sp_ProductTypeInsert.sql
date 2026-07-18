create procedure sp_ProductTypeInsert
@Name nvarchar(50),
@Id int output
as
begin
	set nocount on;

	insert into ProductType (Name) values (@Name)

	set @Id = SCOPE_IDENTITY(); 
	return 0;
end