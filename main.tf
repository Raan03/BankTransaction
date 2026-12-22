terraform {
    required_version = ">= 1.2"

    required_providers{
        azurerm = {
            source = "hashicorp/azurerm",
            version = "~> 4.2"
        }
    }
}

provider "azurerm"{
    features {
        resource_group {
            prevent_deletion_if_contains_resources = false
        }
    }
}

resource "azurerm_resource_group" "rg" {
    name = "rg-transfer-belgiumcentral"
    location = "belgiumcentral"
}

# #MS Api Gateway
 resource "azurerm_service_plan" "plan_apigateway" {
     name                = "plan-apigateway-belgiumcentral"
     location            = azurerm_resource_group.rg.location
     resource_group_name = azurerm_resource_group.rg.name
     os_type             = "Linux"
     sku_name            = "F1" # keep it free for testing
 }

# resource "azurerm_linux_web_app" "appservice-apigateway"{
#     name = "appserv-transaction-belgiumcentral"
#     location = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     service_plan_id = azurerm_service_plan.plan_apigateway.id
#     site_config {
#         always_on = false # for free plan, always_on must be false
#         application_stack {
#             docker_image_name = "nginx:latest"
#         }
#     }
# }

# #MS Transaction
# resource "azurerm_service_plan" "plan_transaction" {
#     name                = "plan-transaction-belgiumcentral"
#     location            = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     os_type             = "Linux"
#     sku_name            = "F1" # keep it free for testing
# }

# resource "azurerm_linux_web_app" "appservice-transaction"{
#     name = "appserv-transaction-belgiumcentral"
#     location = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     service_plan_id = azurerm_service_plan.plan_transaction.id
#     site_config {
#         always_on = false # for free plan, always_on must be false
#         application_stack {
#             docker_image_name = "nginx:latest"
#         }
#     }
# }

#MS Balance
# resource "azurerm_service_plan" "plan_balance" {
#     name                = "plan-balance-belgiumcentral"
#     location            = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     os_type             = "Linux"
#     sku_name            = "F1" # keep it free for testing
# }

# resource "azurerm_linux_web_app" "appservice-balance"{
#     name = "appserv-balance-belgiumcentral"
#     location = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     service_plan_id = azurerm_service_plan.plan_balance.id
#     site_config {
#         always_on = false # for free plan, always_on must be false
#         application_stack {
#             docker_image_name = "nginx:latest"
#         }
#     }
# }

#MS Transfer
# resource "azurerm_service_plan" "plan_transfer" {
#     name                = "plan-transfer-belgiumcentral"
#     location            = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     os_type             = "Linux"
#     sku_name            = "F1" # keep it free for testing
# }

# resource "azurerm_linux_web_app" "appservice-transfer"{
#     name = "appserv-transfer-belgiumcentral"
#     location = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     service_plan_id = azurerm_service_plan.plan_transfer.id
#     site_config {
#         always_on = false # for free plan, always_on must be false
#         application_stack {
#             docker_image_name = "nginx:latest"
#         }
#     }
# }

# #MS Notification
# resource "azurerm_service_plan" "plan_notification" {
#     name                = "plan-notification-belgiumcentral"
#     location            = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     os_type             = "Linux"
#     sku_name            = "F1" # keep it free for testing
# }

# resource "azurerm_linux_web_app" "appservice-notification"{
#     name = "appserv-notification-belgiumcentral"
#     location = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     service_plan_id = azurerm_service_plan.plan_notification.id
#     site_config {
#         always_on = false # for free plan, always_on must be false
#         application_stack {
#             docker_image_name = "nginx:latest"
#         }
#     }
# }

# #BS Transaction
resource "azurerm_mssql_server" "sql_server_transaction" {
  name = "sqlserver-transaction-belgiumcentral"
  location = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  version = "12.0"
  administrator_login = "adminuser"
  administrator_login_password = "Test123!"
}

# resource "azurerm_mssql_database" "sql_database_transaction" {
#   name = "sqldb-transaction-belgiumcentral"
#   server_id = azurerm_mssql_server.sql_server_transaction.id
#   sku_name = "Basic" #4.99/month -- delete to prevent costs
# }

# #BS Balance
resource "azurerm_mssql_server" "sql_server_balance" {
  name = "sqlserver-balance-belgiumcentral"
  location = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  version = "12.0"
  administrator_login = "adminuser"
  administrator_login_password = "Test123!"
}

# resource "azurerm_mssql_database" "sql_database_balance" {
#   name = "sqldb-balance-belgiumcentral"
#   server_id = azurerm_mssql_server.sql_server_balance.id
#   sku_name = "Basic" #4.99/month -- delete to prevent costs
# }

# #BS Transfer
resource "azurerm_mssql_server" "sql_server_transfer" {
  name = "sqlserver-transfer-belgiumcentral"
  location = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  version = "12.0"
  administrator_login = "adminuser"
  administrator_login_password = "Test123!"
}

# resource "azurerm_mssql_database" "sql_database_transfer" {
#   name = "sqldb-transfer-belgiumcentral"
#   server_id = azurerm_mssql_server.sql_server_transfer.id
#   sku_name = "Basic" #4.99/month -- delete to prevent costs
# }

#DB Cosmos 
resource "azurerm_cosmosdb_account" "comosdb_account_notification" {
  name = "account-notification-belgiumcentral"
  resource_group_name = azurerm_resource_group.rg.name
  location = "belgiumcentral"
  offer_type = "Standard"
  consistency_policy {
    consistency_level = "Session"
  }
  geo_location {
    location = "belgiumcentral"
    failover_priority = 0
  }
}

resource "azurerm_cosmosdb_sql_database" "cosmosdb_sql_notification" {
  name = "cosmosdb-notification"
  resource_group_name = azurerm_resource_group.rg.name
  account_name = azurerm_cosmosdb_account.comosdb_account_notification.name
}

# Azure Storage Account
resource "azurerm_storage_account" "storage_account_function" {
  name = "stacfunctbelgiumcentral"
  resource_group_name = azurerm_resource_group.rg.name
  location = "belgiumcentral"
  account_tier = "Standard"
  account_replication_type = "LRS"
}

# Azure function
# resource "azurerm_service_plan" "plan_deadletter" {
#     name                = "plan-deadletter-belgiumcentral"
#     location            = azurerm_resource_group.rg.location
#     resource_group_name = azurerm_resource_group.rg.name
#     os_type             = "Linux"
#     sku_name            = "Y1" 
# }

# resource "azurerm_linux_function_app" "function_app" {
#   name = "funct-deadletter-belgiumcentral"
#   location = "belgiumcentral"
#   resource_group_name = azurerm_resource_group.rg.name
#   service_plan_id = azurerm_service_plan.plan_deadletter.id
#   storage_account_name = azurerm_storage_account.storage_account_function.name
#   storage_account_access_key = azurerm_storage_account.storage_account_function.primary_access_key
#   site_config {
#     always_on = false
#   }
# }

#Azure service bus
resource "azurerm_servicebus_namespace" "sb_transfer"{
    name = "servbus-transfer-belgiumcentral"
    location = "belgiumcentral"
    resource_group_name = azurerm_resource_group.rg.name
    sku = "Standard"
}

#Application Insights
resource "azurerm_application_insights" "app_insights_transfer" {
  name = "appins-transfer-belgiumcentral"
  location = "belgiumcentral"
  resource_group_name = azurerm_resource_group.rg.name
  application_type = "web"
}

#azure keyvault
resource "azurerm_key_vault" "key_vault_transfer" {
    name = "key-transfer-belcentral"
    location = "belgiumcentral"
    resource_group_name = azurerm_resource_group.rg.name
    sku_name = "standard"
    tenant_id = data.azurerm_client_config.current.tenant_id 
}

data "azurerm_client_config" "current"{ }