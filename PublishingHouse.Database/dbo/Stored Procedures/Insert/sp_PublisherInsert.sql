create procedure sp_PublisherInsert
@Name nvarchar(50),
@PublisherId int output
as
begin
	set nocount on;

	insert into Publisher (Name) values (@Name)

	set @PublisherId = SCOPE_IDENTITY();
	return 0;
end