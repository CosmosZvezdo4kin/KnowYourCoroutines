<img src="https://github.com/CosmosZvezdo4kin/KnowYourCoroutines/blob/master/.github/img/know_your_coroutines_logo.png?raw=true" width="30%">

# KnowYourCoroutines
This is a simple plugin for LabAPI that adds some useful commands for debugging MEC coroutines, fixes bugs in the MEC library, and allows you to track coroutine exceptions
> **⚠️ Warning:** Familiarize yourself with the principles of MEC coroutines before using the plugin
# Installation
Put plugin dll from [releases](https://github.com/CosmosZvezdo4kin/KnowYourCoroutines/releases/latest) in `LabAPI/plugins/...`

Put `0Harmony.dll` version `>= 2.2.0` from [Harmony releases](https://github.com/pardeike/Harmony/releases) or [my releases](https://github.com/CosmosZvezdo4kin/KnowYourCoroutines/releases/latest) (the archive will contain 2 folders; choose the version you need) in `LabAPI/dependencies/...`

> [!WARNING]
> If you encounter an error related to an incorrect version of `Harmony` when attempting to launch a server with multiple plugins, please use any version of `Harmony` that is `2.2.0` or higher - as required by the other plugins

# Config

The config is located at `LabAPI/configs/.../KnowYourCoroutines/config.yml`

| Config Name                   | Description                                                                                                                     | Default value |
|-------------------------------|---------------------------------------------------------------------------------------------------------------------------------|---------------|
| patch_methods                 | Patches some MEC methods to fix bugs and improve error tracking. Without enabling this config, the configs below will not work. | false         |
| log_coroutine_error           | Enables logging coroutine errors (shows the name of the coroutine and its fields)<br/><br/>                                     | true          |
| log_coroutine_exception       | Enables logging coroutine exceptions (the default exception logging system in Unity)<br/><br/>                                  | true          |
| kill_coroutine_on_exception   | The name speaks for itself                                                                                                      | true          |

# Commands
| Command          | Description                        | Arguments                              | Required Permission |
|------------------|------------------------------------|----------------------------------------|---------------------|
| coroutine list   | Get list of coroutines by category | (All / Running / Paused) \<GetFields\> | `kyc.list`          |
| coroutine kill   | Kills coroutine by Id              | (Id)                                   | `kyc.kill`          |
| coroutine pause  | Pauses coroutine by Id             | (Id)                                   | `kyc.pause`         |
| coroutine resume | Resumes coroutine by Id            | (Id)                                   | `kyc.resume`        |

# Example of usage
* `coroutine list all` - gets a list of all coroutines
* `coroutine list valid` - get a list of all valid coroutines
* `coroutine list paused` - gets a list of all paused coroutines
* `coroutine list all true` - gets a list of all coroutines with their fields
* `coroutine kill 5` - kills coroutine with Id 5 if it is valid

# FAQ
> **How to enable coroutine exception tracking ?**
>
> Go to the plugin configuration folder at `LabAPI/configs/.../KnowYourCoroutines/` and enable the necessary settings in the `config.yml` file
>

> **How to get coroutine Id ?** 
> 
> Use `coroutines list <category here>`
>
> <img src="https://github.com/CosmosZvezdo4kin/KnowYourCoroutines/blob/master/.github/img/coroutine_id.png?raw=true" width="100%">

> **How to find out the name of the coroutine method from the `CancelWith` method ?** 
> 
> Use `coroutines list <category here> true`
> 
> <img src="https://github.com/CosmosZvezdo4kin/KnowYourCoroutines/blob/master/.github/img/coroutine_list.png?raw=true" width="100%">

> **What is this plugin for ?**
> 
> For fixing errors in MEC library and more accurate debugging of MEC coroutines. And the purposes of such debugging can be as follows:
> * Check for unnecessary duplicate coroutines
> * Check the TPS costs of a coroutine
> * Track exceptions in coroutines