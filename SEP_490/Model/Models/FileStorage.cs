using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Models;

public partial class FileStorage
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public int UploadedBy { get; set; }

    public DateOnly UploadedAt { get; set; }

    public int? ActivityId { get; set; }
    public int? ActivityDetailId { get; set; }

    public int? EventId { get; set; }
    public int? GroupActionId { get; set; }


    [ForeignKey("ActivityId")]
    [InverseProperty("FileStorages")]
    public virtual Activity? Activity { get; set; }

    [ForeignKey("ActivityDetailId")]
    [InverseProperty("FileStorages")]
    public virtual ActivityDetail? ActivityDetail { get; set; }

    [ForeignKey("GroupActionId")]
    [InverseProperty("FileStorages")]
    public virtual GroupAction? GroupAction { get; set; }

    public virtual Event? Event { get; set; }

    [ForeignKey(nameof(UploadedBy))]
    [InverseProperty("FileStorages")]
    public virtual ClubAccount UploadedByNavigation { get; set; } = null!;

}
