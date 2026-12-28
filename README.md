# NET Core API Boilerplate (BervProject.WebApi.Boilerplate)

Net Core Web API Boilerplate for My Project

## .NET Version

> 9.0

## Build Status

| Github Action (Build) | Github Action (Docker) | Azure Pipelines | Codecov |
|:---:|:---:|:---:|:---:|
| [![Build .NET](https://github.com/bervProject/NETCoreAPIBoilerplate/actions/workflows/build-and-dockerize.yml/badge.svg)](https://github.com/bervProject/NETCoreAPIBoilerplate/actions/workflows/build-and-dockerize.yml) | [![Dockerize](https://github.com/bervProject/NETCoreAPIBoilerplate/actions/workflows/docker.yml/badge.svg)](https://github.com/bervProject/NETCoreAPIBoilerplate/actions/workflows/docker.yml)   |  [![Build Status](https://dev.azure.com/berviantoleo/NETCoreWebAPIBoilerplate/_apis/build/status/bervProject.NETCoreAPIBoilerplate?branchName=main)](https://dev.azure.com/berviantoleo/NETCoreWebAPIBoilerplate/_build/latest?definitionId=6&branchName=main) | [![codecov](https://codecov.io/gh/bervProject/NETCoreAPIBoilerplate/branch/main/graph/badge.svg?token=4OP6CFN2PX)](https://codecov.io/gh/bervProject/NETCoreAPIBoilerplate) |

## AWS Parameter Store

The API can load configuration from AWS Systems Manager Parameter Store. It is off by default and turns on when `AWS:ParameterStore:Path` is set. Parameters override values from `appsettings.json`.

| Setting | Description |
|:---|:---|
| `AWS:ParameterStore:Path` | Parameter path prefix, for example `/boilerplate/`. Empty disables the feature. |
| `AWS:ParameterStore:Optional` | Default `true`. Set `false` to fail startup if parameters can't be loaded. |
| `AWS:ParameterStore:ReloadAfterMinutes` | Reload parameters at this interval. Not set by default. |

Enable it in `appsettings.json` or with an environment variable:

```powershell
$env:AWS__ParameterStore__Path = "/boilerplate/"
```

Parameter names map to configuration keys by removing the prefix and turning `/` into `:`. For example:

| Parameter name | Configuration key |
|:---|:---|
| `/boilerplate/ConnectionStrings/Redis` | `ConnectionStrings:Redis` |
| `/boilerplate/AWS/Email/Location` | `AWS:Email:Location` |

AWS credentials and region come from the default AWS SDK chain (environment variables, profile, or IAM role). The identity needs `ssm:GetParametersByPath` on the path, and `kms:Decrypt` for SecureString parameters.

### With the Aspire AppHost

The AppHost forwards the path to `apiservice` when it is set. Region and credentials (`AWS_REGION`, `AWS_PROFILE`, `AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY`, `AWS_SESSION_TOKEN`) are forwarded if present in the AppHost configuration.

```powershell
$env:AWS__ParameterStore__Path = "/boilerplate/"
$env:AWS_REGION = "ap-southeast-1"
aspire start
```

## LICENSE

MIT

```markdown
MIT License

Copyright (c) 2019 Bervianto Leo Pratama's Personal Projects

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
