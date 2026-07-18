create procedure sp_CityGetById
@CityId int
as
begin
	set nocount on;

	if not exists (select 1 from City where CityId = @CityId)
	begin
		raiserror('City does not exists ',16,1)
	end

	select *
	from City
	where CityId = @CityId

	return 0;
end