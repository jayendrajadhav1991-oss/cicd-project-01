pipeline {
    agent any
    environment {
        DOTNET_CLI_HOME="C:\\Program Files\\dotnet"
    }
    stages {
        stage("Checkout") {
            steps {
                checkout scm
            }
        }
        stage("Restore") {
            steps {
                bat "dotnet restore"
            }
        }
        stage("Build") {
            steps {
                bat "dotnet build --configuration Release"
            }
        }
        stage("Test") {
            steps {
                bat "dotnet test --no-restore --configuration Release"
                 //echo "This is Testing Stage. Now it is skipped."
            }
        }
        stage("Publish") {
            steps {
                bat "dotnet publish --no-restore --configuration Release --output=.\\publish"
            }
        }
      stage('Deployment') {
    steps {
        bat '''
            echo Stopping IIS App Pool...
            %windir%\\system32\\inetsrv\\appcmd stop apppool /apppool.name:"cicd1"

            timeout /t 5 /nobreak

            echo Deleting old deployment...
            if exist "C:\\inetpub\\wwwroot\\cicd1" (
                rmdir /q /s "C:\\inetpub\\wwwroot\\cicd1"
            )

            echo Creating deployment folder...
            mkdir "C:\\inetpub\\wwwroot\\cicd1"

            echo Copying new files...
            xcopy /E /Y /I "publish\\*" "C:\\inetpub\\wwwroot\\cicd1\\"

            echo Starting IIS App Pool...
            %windir%\\system32\\inetsrv\\appcmd start apppool /apppool.name:"cicd1"
        '''
           }
        }

    }
}
