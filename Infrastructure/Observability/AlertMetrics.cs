using Prometheus;

namespace AlertManagementAPI.Infrastructure.Observability
{
    public class AlertMetrics
    {
        public static readonly Counter AlertsCreated = Metrics
            .CreateCounter(
            "alerts_created_total",
            "Total number of alerts created.",
            new CounterConfiguration
            {
                LabelNames = ["area"]
            });

        public static readonly Counter AlertsPublished = Metrics
            .CreateCounter(
            "alerts_published_total",
            "Total number of alerts published.",
            new CounterConfiguration
            {
                LabelNames = ["area"]
            });

        public static readonly Counter AlertsCancelled = Metrics
            .CreateCounter(
            "alerts_cancelled_total",
            "Total number of alerts cancelled.",
            new CounterConfiguration
            {
                LabelNames = ["area"]
            });

        public static readonly Counter AlertsPublishRejected = Metrics
            .CreateCounter(
            "alerts_publish_rejected_total",
            "Total number of rejected publish attempts.",
            new CounterConfiguration
            {
                LabelNames = ["area"]
            });
    }
}
