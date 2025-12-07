using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public class RepositoryDto
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public List<string> Languages { get; set; }
        public DateTimeOffset LastCommit { get; set; }
    }
}
