contexts=(
  AppointmentsDbContext
  AuditsDbContext
  DeclarationsDbContext
  EmployeesDbContext
  InsurersDbContext
  PatientsDbContext
  ReferralsDbContext
  TreatmentsDbContext
)

for ctx in "${contexts[@]}"
do
  echo "Creating migration for context: $ctx"
  dotnet ef migrations add Default --context $ctx
done