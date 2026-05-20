import 'package:flutter/material.dart';
import '../../../core/constants/app_colors.dart';
import '../../../core/constants/app_spacing.dart';

class StatCard extends StatelessWidget {
  final String        title;
  final String        value;
  final IconData      icon;
  final Color?        iconColor;
  final String?       subtitle;
  final VoidCallback? onTap;

  const StatCard({
    super.key,
    required this.title,
    required this.value,
    required this.icon,
    this.iconColor,
    this.subtitle,
    this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    final c      = AppColors.of(context);
    final accent = iconColor ?? c.primary;

    return GestureDetector(
      onTap: onTap,
      child: Container(
        decoration: BoxDecoration(
          color:        Theme.of(context).colorScheme.surface,
          borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
          border:       Border.all(color: c.border, width: 0.8),
        ),
        clipBehavior: Clip.antiAlias,
        child: Stack(
          children: [
            // Decorative corner glow — subtle brand accent
            Positioned(
              top:   -24,
              right: -24,
              child: Container(
                width:  88,
                height: 88,
                decoration: BoxDecoration(
                  shape: BoxShape.circle,
                  color: accent.withOpacity(0.08),
                ),
              ),
            ),

            // Card content — Positioned.fill gives the Column bounded height
            // so Spacer works correctly inside a Stack
            Positioned.fill(
              child: Padding(
                padding: const EdgeInsets.all(AppSpacing.md),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    // Icon badge
                    Container(
                      width:  36,
                      height: 36,
                      decoration: BoxDecoration(
                        color:        accent.withOpacity(0.12),
                        borderRadius: BorderRadius.circular(AppSpacing.radiusSm),
                      ),
                      child: Icon(icon, color: accent, size: 18),
                    ),

                    const Spacer(),

                    // Large clean value — no colored badge wrapper
                    Text(
                      value,
                      style: TextStyle(
                        fontSize:      28,
                        fontWeight:    FontWeight.w700,
                        color:         c.textPrimary,
                        height:        1.0,
                        letterSpacing: -0.5,
                      ),
                    ),
                    const SizedBox(height: 4),

                    // Title
                    Text(
                      title,
                      style: TextStyle(
                        fontSize:   11,
                        fontWeight: FontWeight.w500,
                        color:      c.textSecondary,
                        height:     1.3,
                      ),
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                    ),

                    if (subtitle != null)
                      Text(
                        subtitle!,
                        style: TextStyle(
                          fontSize: 10,
                          color:    c.textSecondary.withOpacity(0.65),
                          height:   1.3,
                        ),
                        maxLines: 1,
                        overflow: TextOverflow.ellipsis,
                      ),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
