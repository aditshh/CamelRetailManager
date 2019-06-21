using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Description;
using Swashbuckle.Swagger;

//https://stackoverflow.com/questions/51117655/how-to-use-swagger-in-asp-net-webapi-2-0-with-token-based-authentication

/*
 *r1hGDzDeRrdQSXoGHYoqud7ZbOnnQ5B6H3CjbtgYwCrIj7IeRkJB1PGXocncjqfKPpbHnyoxCaVw01MgH7rqZAUmzPQs7MXnifjNXEm4L85nVgs55E4R15S3TVVSKC4GwT-VDFFzGOP_06U67EKZsOnuCkc54iOoyR-iic8w8Now4TO2_arTY2gQhOQge-wLpQwJflFa1FtxkpsNMm5IkNPLhsfVHWxGSMKnQ2LnaYh-BPSMSLD80COtx9i7seB0qB-8v54SBKE3i4WlnxmzZ3hDx6qeoEIW8vNzKkIogGun4raKSNFswRGpX308SiJ2BvmwXfriA-Nsh0poob7mmOtIyNU2BrBgHJL1qLL0JEo4UtayZZ1y8HdLk26whzh_Zs01BcBpT2jYeuXA-Q1clbnSQqo7dPjBifwKGfWNF7gwxDwKnDDYAO_X2qfsdQd4o34ZmAM1kc1DmFLj9nzUc0LnVJ-Uzn_OUou_G5vazx2zQDXTS_yVE79LZ32OaMyl
 */

namespace CRMDataManager.App_Start
{
    public class AuthTokenOperation : IDocumentFilter
    {
        public void Apply(SwaggerDocument swaggerDoc, SchemaRegistry schemaRegistry, IApiExplorer apiExplorer)
        {
            swaggerDoc.paths.Add("/token", new PathItem
            {
                post = new Operation
                {
                    tags = new List<string>() { "Auth"},
                    consumes = new List<string>
                    {
                        "application/x-www-form-urlencoded"
                    },
                    parameters = new List<Parameter>
                    {
                        new Parameter
                        {
                            type = "string",
                            name = "grant_type",
                            required= true,
                            @in = "formData",
                            @default = "password"
                        },
                        new Parameter
                        {
                            type = "string",
                            name = "username",
                            required= false,
                            @in = "formData"
                        },
                        new Parameter
                        {
                            type = "string",
                            name = "password",
                            required= false,
                            @in = "formData"
                        }
                    }
                }
            });
        }
    }
}