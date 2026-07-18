create procedure sp_GenderInsert
@GenderType char(1),
@Id int output
as
begin
	set nocount on;

	insert into Gender (GenderType) values (@GenderType)

	set @Id = SCOPE_IDENTITY();
	return 1;
end