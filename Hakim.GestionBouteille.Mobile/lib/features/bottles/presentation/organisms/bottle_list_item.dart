import 'package:flutter/material.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../domain/entities/bottle.dart';

class BottleListItem extends StatefulWidget {
  final Bottle        bottle;
  final VoidCallback? onTap;

  const BottleListItem({super.key, required this.bottle, this.onTap});

  @override
  State<BottleListItem> createState() => _BottleListItemState();
}

class _BottleListItemState extends State<BottleListItem> {
  bool _pressed = false;

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);

    return AnimatedScale(
      scale:    _pressed ? 0.98 : 1.0,
      duration: const Duration(milliseconds: 100),
      curve:    Curves.easeOut,
      child: GestureDetector(
        onTap:       widget.onTap,
        onTapDown:   (_) => setState(() => _pressed = true),
        onTapUp:     (_) => setState(() => _pressed = false),
        onTapCancel: ()  => setState(() => _pressed = false),
        child: Container(
          margin:       const EdgeInsets.only(bottom: AppSpacing.sm),
          clipBehavior: Clip.antiAlias,
          decoration: BoxDecoration(
            color:        Theme.of(context).cardColor,
            borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
            border:       Border.all(color: c.border, width: 0.8),
          ),
          child: Stack(
            children: [
              // Left accent bar — Positioned fills full height of the Stack
              Positioned(
                left: 0, top: 0, bottom: 0,
                child: Container(width: 3, color: c.primary),
              ),

              // Card content — left padding offset for the accent bar
              Padding(
                padding: const EdgeInsets.fromLTRB(
                  AppSpacing.md + 3,
                  AppSpacing.md,
                  AppSpacing.sm,
                  AppSpacing.md,
                ),
                child: Row(
                  children: [
                    // Icon badge
                    Container(
                      width:  40,
                      height: 40,
                      decoration: BoxDecoration(
                        color:        c.primary.withOpacity(0.08),
                        borderRadius: BorderRadius.circular(AppSpacing.radiusSm),
                      ),
                      child: Icon(
                        Icons.propane_tank_outlined,
                        color: c.primary,
                        size:  20,
                      ),
                    ),
                    const SizedBox(width: AppSpacing.md),

                    // Info
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Row(
                            children: [
                              AppText(
                                'UID: ${widget.bottle.uidHex}',
                                variant: TextVariant.label,
                              ),
                              const Spacer(),
                              Container(
                                padding: const EdgeInsets.symmetric(
                                    horizontal: 8, vertical: 2),
                                decoration: BoxDecoration(
                                  color:        c.secondary.withOpacity(0.10),
                                  borderRadius: BorderRadius.circular(20),
                                ),
                                child: Text(
                                  widget.bottle.typeName,
                                  style: TextStyle(
                                    fontSize:   10,
                                    fontWeight: FontWeight.w600,
                                    color:      c.secondary,
                                  ),
                                ),
                              ),
                            ],
                          ),
                          const SizedBox(height: 3),
                          Row(
                            children: [
                              if (widget.bottle.manufacturer != null)
                                Expanded(
                                  child: AppText(
                                    widget.bottle.manufacturer!,
                                    variant:  TextVariant.caption,
                                    overflow: true,
                                  ),
                                ),
                              if (widget.bottle.weight != null)
                                AppText(
                                  '${widget.bottle.weight} kg',
                                  variant: TextVariant.caption,
                                  color:   c.textSecondary,
                                ),
                            ],
                          ),
                        ],
                      ),
                    ),
                    const SizedBox(width: AppSpacing.sm),
                    Icon(
                      Icons.chevron_right,
                      color: c.textSecondary.withOpacity(0.5),
                      size:  16,
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
