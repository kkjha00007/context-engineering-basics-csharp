# Order Processing Operations Handbook

## Service Overview
The Order Intake service receives purchase orders from partner systems, validates the payload, and publishes accepted orders to the fulfilment queue. The service is owned by the Integration Operations group.

## Runbook: First Checks
For a failed order, capture the order ID and correlation ID. Check the Order Intake application logs and the dead-letter queue. Confirm whether the failure happened during schema validation, partner authentication, or queue publishing. Do not replay a message until the original failure reason is understood.

## Retry Policy
A message may be retried no more than 3 times after the underlying issue is corrected. Repeated retries without a correction can create duplicate downstream work. Record each retry against the correlation ID.

## Rollback Procedure
After a deployment, monitor the error rate. If the error rate remains above 5% for 10 minutes, roll back to the previous release and notify the Integration Operations lead. Preserve logs and failed message samples for follow-up analysis.

## Dependencies
Order Intake depends on the partner API, the schema registry, and the fulfilment queue. A partner API outage should be escalated to the partner support contact. Queue publishing failures should be checked with the messaging platform team.

## Change Calendar
The platform maintenance window is normally scheduled for the second Sunday of each month. Routine patching notices are sent to service owners one week in advance.

## Office Facilities
The office has visitor Wi-Fi, meeting rooms, lockers, and a cafeteria. Employees should book meeting rooms through the internal calendar.

## Travel Policy
Business travel requires manager approval. Employees should use the approved booking portal and submit receipts within ten working days.

## Training Catalogue
The company offers courses in communication, leadership, cloud fundamentals, and secure coding. Team members can discuss training plans during quarterly development reviews.

## Data Retention
Application logs are retained for 30 days in the standard environment. Security audit records follow the central security retention policy.
