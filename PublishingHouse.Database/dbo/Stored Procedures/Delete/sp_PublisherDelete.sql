create procedure sp_PublisherDelete
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from Publisher where PublisherId = @Id and IsActive = 1)
	begin
		raiserror('publisher does not exists or is inactive',16,1)
		return 1
	end

	update Publisher
		set IsActive =0,
			UpdateDate = GETDATE()
	where PublisherId = @Id

	return 0;
end