using System;
using System.Collections.Generic;

namespace MapIdeaHub.BirSign.SharedKernel.Dtos
{
    /// <summary>Request to add missing private roles; no existing roles or claims are changed.</summary>
    public sealed class AddSoftwareRolesRequest
    {
        public List<NewSoftwareRole> Roles { get; set; } = new List<NewSoftwareRole>();
    }

    public sealed class NewSoftwareRole
    {
        /// <summary>Stable key in the calling software (required, maximum 500 characters).</summary>
        public string SourcePrimaryKey { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
    }

    public sealed class SoftwareRoleEntry
    {
        public Guid Id { get; set; }
        public string SourcePrimaryKey { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public sealed class AddSoftwareRolesResult
    {
        public Guid SoftwareId { get; set; }
        public string SoftwareName { get; set; }
        public List<SoftwareRoleEntry> Added { get; set; }
        public List<string> Existing { get; set; }
    }

    public sealed class SoftwareRolesPage
    {
        public Guid SoftwareId { get; set; }
        public string SoftwareName { get; set; }
        public List<SoftwareRoleEntry> Roles { get; set; }
        public int TotalCount { get; set; }
    }
}