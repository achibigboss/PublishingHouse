create procedure sp_CityUpdate
@CityId int,
@Name nvarchar(50)
as
begin 
	set nocount on;

	if not exists (select 1 from City where CityId = @CityId)
	begin
		raiserror('City does not exists',16,1)
		return 1
	end

	Update City
		set Name = @Name,
			UpdateDate = GETDATE()
	where CityId = @CityId and
	Name != @Name

	return 0;
end