import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../domain/entities/event.dart';

class EventListItem extends StatefulWidget {
  final BottleEvent   event;
  final VoidCallback? onTap;

  const EventListItem({super.key, required this.event, this.onTap});

  @override
  State<EventListItem> createState() => _EventListItemState();
}

class _EventListItemState extends State<EventListItem> {
  bool _pressed = false;

  Color _accent(AppColors c) => switch (widget.event.command) {
    1 => c.primary,
    2 => c.secondary,
    3 => c.warning,
    4 => c.error,
    5 => c.purple,
    _ => c.textSecondary,
  };

  IconData _operationIcon() => switch (widget.event.command) {
    1 => Icons.local_gas_station_outlined,
    2 => Icons.verified_outlined,
    3 => Icons.build_outlined,
    4 => Icons.cancel_outlined,
    5 => Icons.swap_horiz_outlined,
    _ => Icons.bolt_outlined,
  };

  @override
  Widget build(BuildContext context) {
    final c      = AppColors.of(context);
    final accent = _accent(c);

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
            color:        Theme.of(context).colorScheme.surface,
            borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
            border:       Border.all(color: c.border, width: 0.8),
          ),
          child: Stack(
            children: [
              // Left accent bar — color = operation type
              Positioned(
                left: 0, top: 0, bottom: 0,
                child: Container(width: 3, color: accent),
              ),

              // Content
              Padding(
                padding: const EdgeInsets.fromLTRB(
                  AppSpacing.md + 3,
                  AppSpacing.sm + AppSpacing.xs,
                  AppSpacing.md,
                  AppSpacing.sm + AppSpacing.xs,
                ),
                child: Row(
                  crossAxisAlignment: CrossAxisAlignment.center,
                  children: [
                    // Operation icon badge
                    Container(
                      width:  36,
                      height: 36,
                      decoration: BoxDecoration(
                        color:        accent.withOpacity(0.10),
                        borderRadius: BorderRadius.circular(AppSpacing.radiusSm),
                      ),
                      child: Icon(_operationIcon(), color: accent, size: 18),
                    ),
                    const SizedBox(width: AppSpacing.md),

                    // UID + terminal
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Text(
                            'UID: ${widget.event.uidHex}',
                            style: TextStyle(
                              fontSize:   13,
                              fontWeight: FontWeight.w600,
                              color:      c.textPrimary,
                              height:     1.3,
                            ),
                          ),
                          const SizedBox(height: 2),
                          Text(
                            widget.event.site ?? '—',
                            style: TextStyle(
                              fontSize: 11,
                              color:    c.textSecondary,
                              height:   1.3,
                            ),
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                          ),
                        ],
                      ),
                    ),
                    const SizedBox(width: AppSpacing.sm),

                    // Operation badge + time
                    Column(
                      crossAxisAlignment: CrossAxisAlignment.end,
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Container(
                          padding: const EdgeInsets.symmetric(
                              horizontal: 8, vertical: 3),
                          decoration: BoxDecoration(
                            color:        accent.withOpacity(0.10),
                            borderRadius: BorderRadius.circular(20),
                          ),
                          child: Text(
                            widget.event.operation,
                            style: TextStyle(
                              fontSize:   11,
                              fontWeight: FontWeight.w600,
                              color:      c.badgeTextFor(accent),
                              height:     1.2,
                            ),
                          ),
                        ),
                        const SizedBox(height: 4),
                        Text(
                          DateFormat('HH:mm').format(
                              widget.event.currentDate.toLocal()),
                          style: TextStyle(
                            fontSize: 11,
                            color:    c.textSecondary,
                            height:   1.3,
                          ),
                        ),
                      ],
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
