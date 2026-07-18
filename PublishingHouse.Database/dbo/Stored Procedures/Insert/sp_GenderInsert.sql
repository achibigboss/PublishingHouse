create procedure sp_GenderInsert
@GenderType char(1),
@GenderId int output
as
begin
	set nocount on;

	insert into Gender (GenderType) values (@GenderType)

	set @GenderId = SCOPE_IDENTITY();
	return 1;
end