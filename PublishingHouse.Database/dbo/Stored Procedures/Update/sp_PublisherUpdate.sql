create procedure sp_PublisherUpdate
@PublisherId int,
@Name nvarchar(50)
as
begin
	set nocount on;

	if not exists (select 1 from Publisher where PublisherId = @PublisherId and IsActive = 1)
	begin
		raiserror('Publisher does not exists or is Inactive',16,1)
		return 1
	end

	update Publisher
		set Name = @Name,
			UpdateDate = GETDATE()
	where PublisherId = @PublisherId
	and Name != @Name

	return 0;
end