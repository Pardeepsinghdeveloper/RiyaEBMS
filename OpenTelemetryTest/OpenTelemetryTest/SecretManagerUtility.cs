using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Extensions.Caching;
using System.Text.Json;

namespace Hotel.SupplierBase
{

    public class SecretManagerUtility
    {
        private static object instanceLock = new object();
        private static SecretManagerUtility instance;
        private readonly SecretsManagerCache _secClient;

        private SecretManagerUtility()
        {
            _secClient = new SecretsManagerCache(new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION"))));

        }

        /// <summary>
        /// Aquire instance to fetch secrete values from aws secret manager
        /// </summary>
        public static SecretManagerUtility Instance
        {
            get
            {
                if (instance != null)
                {
                    return instance;
                }
                else
                {
                    lock (instanceLock)
                    {
                        if (instance != null)
                        {
                            return instance;
                        }
                        else
                        {

                            instance = new SecretManagerUtility();

                            return instance;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Get secret value using its key as index
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Set of key values</returns>
        /// <summary>
        /// Get secret value using its key as index
        /// </summary>
        /// <param name="key"></param>
        /// <returns>Set of key values</returns>
        public JsonDocument this[string key]
        {
            get
            {

                try
                {
                    var loggingConnectionString = _secClient.GetSecretString(key).Result;
                    var loggingConnectionDocument = JsonDocument.Parse(loggingConnectionString);

                    return loggingConnectionDocument;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }

    }
}
