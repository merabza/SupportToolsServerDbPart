using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportToolsServerCore.Domain.Primitives;
using SupportToolsServerCore.Domain.ProjectModelTemplates;

namespace SupportToolsServerDbPart.Db.Configurations;

public sealed class ProjectModelTemplateConfiguration : IEntityTypeConfiguration<ProjectModelTemplate>
{
    public void Configure(EntityTypeBuilder<ProjectModelTemplate> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Name).IsUnique();

        builder.Property(x => x.Id).HasConversion(projectModelTemplateId => projectModelTemplateId.Value,
            guidValue => new ProjectModelTemplateId(guidValue)).IsRequired();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(ProjectModelTemplate.NameMaxLength);

        //nvarchar(max). ზომას ვალიდატორი ზღუდავს (StsProjectModelTemplateDataModel.ContentMaxBytes)
        builder.Property(x => x.Content).IsRequired();

        //optimistic concurrency-ის token-ი (CLAUDE.md, Registry conventions)
        builder.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(EntityVersion.Initial);
    }
}
