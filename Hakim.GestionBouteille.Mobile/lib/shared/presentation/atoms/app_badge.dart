import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';

enum BadgeStatus { active, warning, error, neutral, info }

class AppBadge extends StatelessWidget {
  final String      label;
  final BadgeStatus status;

  const AppBadge({super.key, required this.label, this.status = BadgeStatus.neutral});

  @override
  Widget build(BuildContext context) {
    final c      = AppColors.of(context);
    final accent = switch (status) {
      BadgeStatus.active  => c.success,
      BadgeStatus.warning => c.warning,
      BadgeStatus.error   => c.error,
      BadgeStatus.info    => c.secondary,
      BadgeStatus.neutral => c.textSecondary,
    };
    final bg   = c.badgeBgFor(accent);
    final text = c.badgeTextFor(accent);

    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(
        color:        bg,
        borderRadius: BorderRadius.circular(20),
        border:       Border.all(color: accent.withOpacity(0.35)),
      ),
      child: Text(
        label,
        style: TextStyle(
          fontSize:   11,
          color:      text,
          fontWeight: FontWeight.w600,
          height:     1.2,
        ),
      ),
    );
  }
}
