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
        stage("Deployment") {
           steps {
                bat '''
                        if exist "C:\\inetpub\\wwwroot\\coreapiswithtesting" rmdir /q /s "C:\\inetpub\\wwwroot\\coreapiswithtesting" 
                        mkdir "C:\\inetpub\\wwwroot\\coreapiswithtesting"
                    '''
                bat "C:\\Windows\\System32\\xcopy.exe /E /Y /I publish\\* C:\\inetpub\\wwwroot\\coreapiswithtesting\\"    
           }
        }

    }
}
