import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../../shared/presentation/molecules/operation_tag.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../../../core/utils/operation_helper.dart';
import '../../domain/entities/dashboard_summary.dart';

class RecentEventsList extends StatelessWidget {
  final List<RecentEvent> events;

  const RecentEventsList({super.key, required this.events});

  @override
  Widget build(BuildContext context) {
    if (events.isEmpty) {
      return const Padding(
        padding: EdgeInsets.symmetric(vertical: AppSpacing.lg),
        child: Center(child: AppText('Aucun événement récent', variant: TextVariant.caption)),
      );
    }

    return Column(
      children: events.map((e) => _EventTile(event: e)).toList(),
    );
  }
}

class _EventTile extends StatelessWidget {
  final RecentEvent event;
  const _EventTile({required this.event});

  @override
  Widget build(BuildContext context) {
    return Container(
      margin: const EdgeInsets.only(bottom: AppSpacing.sm),
      padding: const EdgeInsets.all(AppSpacing.md),
      decoration: BoxDecoration(
        color:        Theme.of(context).cardColor,
        borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
        border:       Border.all(color: AppColors.of(context).border, width: 0.8),
      ),
      child: Row(
        children: [
          Container(
            width: 40, height: 40,
            decoration: BoxDecoration(
              color:        AppColors.of(context).primary.withOpacity(0.08),
              borderRadius: BorderRadius.circular(10),
            ),
            child: Icon(Icons.bolt, color: AppColors.of(context).primary, size: 20),
          ),
          const SizedBox(width: AppSpacing.md),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    AppText(
                      'UID: ${OperationHelper.formatUid(event.uid)}',
                      variant: TextVariant.label,
                    ),
                    const Spacer(),
                    OperationTag(command: event.command),
                  ],
                ),
                const SizedBox(height: 2),
                AppText(
                  DateFormat('dd/MM/yyyy HH:mm').format(event.currentDate.toLocal()),
                  variant: TextVariant.caption,
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
