
param(
    [Parameter(Mandatory = $true)]
    [ValidateRange(1, 8)]
    [int]$Step
)

$ErrorActionPreference = "Stop"

# ==========================================
# OPENMES AZURE DEPLOYMENT CONFIGURATION
# ==========================================

$ResourceGroup = "rg-openmes-dev"
$Location      = "westeurope"
$ProjectName   = "openmes"

# ==========================================
# HELPER FUNCTIONS
# ==========================================

function Show-Step($Number, $Description) {
    Write-Host ""
    Write-Host "======================================" -ForegroundColor Cyan
    Write-Host "STEP $Number : $Description" -ForegroundColor Cyan
    Write-Host "======================================" -ForegroundColor Cyan
}

function Confirm-Continue {
    $answer = Read-Host "Continue? (Y/N)"
    if ($answer -ne "Y") {
        throw "Step cancelled by user."
    }
}

# ==========================================
# DEPLOYMENT STEPS
# ==========================================

switch ($Step) {

    1 {
        Show-Step 1 "Check prerequisites"

        if (-not (Get-Command az -ErrorAction SilentlyContinue)) {
            throw "Azure CLI is not installed."
        }

        az version
        Write-Host "Prerequisites check completed." -ForegroundColor Green
    }

    2 {
        Show-Step 2 "Connect to Azure"

        az login

        if ($LASTEXITCODE -ne 0) {
            throw "Azure login failed."
        }

        az account list --output table
    }

    3 {
        Show-Step 3 "Check active subscription"

        az account show --output table

        if ($LASTEXITCODE -ne 0) {
            throw "No active Azure subscription."
        }

        Write-Host "Subscription check completed." -ForegroundColor Green
    }

    4 {
        Show-Step 4 "Create Resource Group"

        Confirm-Continue

        az group create `
            --name $ResourceGroup `
            --location $Location

        if ($LASTEXITCODE -ne 0) {
            throw "Resource Group creation failed."
        }
    }

    default {
        Write-Host "This deployment step has not been implemented yet."
    }
}

Write-Host ""
Write-Host "STEP $Step FINISHED." -ForegroundColor Green
