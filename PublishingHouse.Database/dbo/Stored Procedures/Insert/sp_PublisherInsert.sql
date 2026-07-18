create procedure sp_PublisherInsert
@Name nvarchar(50),
@Id int output
as
begin
	set nocount on;

	insert into Publisher (Name) values (@Name)

	set @Id = SCOPE_IDENTITY();
	return 0;
end