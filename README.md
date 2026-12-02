# READINESS

## GoodReads look a like API

### How to run everything

There are two main ways to run the Rest API, the first one with the run scripts and the second one with sequential commands
**1) Run scripts**
You can choose to run either depending on you operating system, the -d flag allows you to also call the docker compose file (detached from terminal)
```bash
./run.bat # This is for windows (ends in .bat)
sh ./run.sh # This is for linux users (if you use git bash)
##Docker Flag
./run.bat -d | --d | docker
sh ./run.sh -d | --d | docker
```

**2) Sequential commands**
```bash
# First execute the docker container
docker compose up -d # -d = detach, it simply doens't put you into a console
# Secondly create the migrations for the database
dotnet ef migrations add initMigration
# Thirdly just run the dotnet API, you can either run from the editor itself, or use the cli as follows
dotnet run # If only for debug purposes run 'dotnet build', it WON'T apply the migrations
```

#### How to stop the program with a clean db
Simply run:
```bash
docker compose down
```
This will remove the container, but keeps the images stored locally to be used another time.
Afterwards, you can simply re-run the program as specified before and you will have a clean db

### Precautions
The Migrations folder does not go into git, because of that you will have to generate them whenever you change to another branch. The following commands will aid you in case you need to create a migration and apply a newly created one.

```bash
dotnet ef migrations add <name of migration> ## This creates a new migration, normally they are done when there are changes on the entities for the database
```

```bash
dotnet ef database update ## This updates the migration on the database, it's an apply for the newly created migration, this isn't that bad to apply, but the Program.cs file already does that for us
```
### Testing

In order to run the tests call `dotnet test readiness.test`, this will call and run the unit tests present in that folder

If you want to check the coverage report run the following command:
```bash
dotnet test readiness.Tests --collect:"XPlat Code Coverage" --settings readiness.Tests/coverage.runsettings
```

This will generate a "coverage.cobertura.xml" file which is not very readable, for this you can run the following command:

```bash
#Linux or git bash
dotnet reportgenerator \
  -reports:"readiness.Tests/TestResults/**/coverage.cobertura.xml" \
  -targetdir:readiness.Tests/coveragereport \
  -classfilters:"+*Service" \
  -reporttypes:Html

#Windows
dotnet reportgenerator -reports:"readiness.Tests/TestResults/**/coverage.cobertura.xml" -targetdir:readiness.Tests/coveragereport -classfilters:"+*Service" -reporttypes:Html
```

**Note**: To run this report generator tool, you have to install it with `dotnet tool install -g dotnet-reportgenerator-globaltool`

### Authentication
To have the auth functioning you are going to have to use the jwt Key found at the root of the project at ./.env.template,
because this is not a .env file of it self you have to change it to just '.env', by simply removing the '.template' part.
You can do this by renaming or doing this on the terminal `cp .env.template .env`.

**Note**: even though you should remove the '.template' part of the file, you should always leave at least one '.env.template' file
on the project root so other people can use it fo them selfs.

### Paths
To check the available paths check the following url: `http://localhost:5000/swagger/index.html`

If you want to use Postman check the following url: `http://localhost:5000/openapi/v1.json`
Download that JSON and import it onto Postman

### Performance tests
To run the performance test tun the following command:
```bash
jmeter -n -t plan.jmx -l <dir>/results.jtl -e -o <dir>/report/
```
The <dir> stands for your directory of choosing, dont put them inside the same test sepecification, create new directories for them.

Another way to run:
```bash
RUN=stress-$(date +%Y%m%d-%H%M)
mkdir $RUN
jmeter -n -t plan.jmx -l $RUN/results.jtl -e -o $RUN/report/
```
