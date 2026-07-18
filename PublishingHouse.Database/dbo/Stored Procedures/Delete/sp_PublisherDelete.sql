create procedure sp_PublisherDelete
@PublisherId int
as
begin
	set nocount on;

	if not exists (select 1 from Publisher where PublisherId = @PublisherId and IsActive = 1)
	begin
		raiserror('publisher does not exists or is inactive',16,1)
		return 1
	end

	update Publisher
		set IsActive =0,
			UpdateDate = GETDATE()
	where PublisherId = @PublisherId

	return 0;
end