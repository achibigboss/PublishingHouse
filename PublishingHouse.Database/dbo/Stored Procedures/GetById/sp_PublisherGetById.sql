create procedure sp_PublisherGetById
@PublisherId int
as
begin
	set nocount on;

	if not exists (select 1 from Publisher where PublisherId = @PublisherId and IsActive = 1)
	begin
		raiserror('Publisher does not exists or is Inactive',16,1)
		return 1
	end

	select *
	from Publisher
	where PublisherId = @PublisherId

	return 0;
end