import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../domain/entities/terminal.dart';

class TerminalCard extends StatefulWidget {
  final Terminal     terminal;
  final VoidCallback onTap;

  const TerminalCard({super.key, required this.terminal, required this.onTap});

  @override
  State<TerminalCard> createState() => _TerminalCardState();
}

class _TerminalCardState extends State<TerminalCard> {
  bool _pressed = false;

  // ── Helpers ──────────────────────────────────────────────────────────────────

  Color _statusColor(AppColors c) => switch (widget.terminal.status) {
    TerminalStatus.active      => c.success,
    TerminalStatus.inactive    => c.error,
    TerminalStatus.maintenance => c.warning,
  };

  String _lastActivityLabel() {
    final at = widget.terminal.lastActivityAt;
    if (at == null) return '—';
    final now  = DateTime.now();
    final diff = now.difference(at);
    if (diff.inMinutes < 1)  return 'À l\'instant';
    if (diff.inMinutes < 60) return 'Il y a ${diff.inMinutes}m';
    if (diff.inHours   < 24) return DateFormat('HH:mm').format(at);
    if (diff.inDays    < 7)  return 'Il y a ${diff.inDays}j';
    return DateFormat('dd/MM/yy').format(at);
  }

  // ── Build ─────────────────────────────────────────────────────────────────────

  @override
  Widget build(BuildContext context) {
    final c           = AppColors.of(context);
    final statusColor = _statusColor(c);

    return AnimatedScale(
      scale:    _pressed ? 0.98 : 1.0,
      duration: const Duration(milliseconds: 100),
      curve:    Curves.easeOut,
      child: GestureDetector(
        onTap:       () { widget.onTap(); },
        onTapDown:   (_) => setState(() => _pressed = true),
        onTapUp:     (_) => setState(() => _pressed = false),
        onTapCancel: ()  => setState(() => _pressed = false),
        child: Container(
          decoration: BoxDecoration(
            color:        Theme.of(context).colorScheme.surface,
            borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
            border:       Border.all(color: c.border, width: 0.5),
          ),
          padding: const EdgeInsets.all(AppSpacing.md),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // ── Main row ───────────────────────────────────────────────
              Row(
                crossAxisAlignment: CrossAxisAlignment.center,
                children: [
                  // Status dot
                  Container(
                    width:  10,
                    height: 10,
                    decoration: BoxDecoration(
                      color:  statusColor,
                      shape:  BoxShape.circle,
                      boxShadow: [
                        BoxShadow(
                          color:       statusColor.withOpacity(0.35),
                          blurRadius:  6,
                          spreadRadius: 1,
                        ),
                      ],
                    ),
                  ),
                  const SizedBox(width: AppSpacing.sm),

                  // Name + ID
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          widget.terminal.name,
                          style: TextStyle(
                            fontSize:   14,
                            fontWeight: FontWeight.w500,
                            color:      c.textPrimary,
                            height:     1.3,
                          ),
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                        ),
                        const SizedBox(height: 2),
                        Text(
                          'ID: ${widget.terminal.id}',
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

                  // Last activity + arrow
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      Text(
                        _lastActivityLabel(),
                        style: TextStyle(
                          fontSize: 11,
                          color:    c.textSecondary,
                          height:   1.3,
                        ),
                      ),
                      const SizedBox(height: 2),
                      Icon(
                        Icons.chevron_right,
                        size:  18,
                        color: c.textSecondary,
                      ),
                    ],
                  ),
                ],
              ),

              // ── Bottom row: events badge + location ────────────────────
              if (widget.terminal.totalEvents > 0 ||
                  widget.terminal.location != null) ...[
                const SizedBox(height: AppSpacing.sm),
                Container(
                  height: 0.5,
                  color:  c.border,
                  margin: const EdgeInsets.only(bottom: AppSpacing.sm),
                ),
                Row(
                  children: [
                    // Events badge
                    if (widget.terminal.totalEvents > 0)
                      _Badge(
                        label: '${widget.terminal.totalEvents} événement'
                            '${widget.terminal.totalEvents > 1 ? 's' : ''}',
                        accent: c.primary,
                        c:      c,
                      ),

                    // Location
                    if (widget.terminal.location != null) ...[
                      if (widget.terminal.totalEvents > 0)
                        const SizedBox(width: AppSpacing.sm),
                      Icon(Icons.location_on_outlined,
                          size: 12, color: c.textSecondary),
                      const SizedBox(width: 2),
                      Expanded(
                        child: Text(
                          widget.terminal.location!,
                          style: TextStyle(
                            fontSize: 11,
                            color:    c.textSecondary,
                            height:   1.3,
                          ),
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                    ],
                  ],
                ),
              ],
            ],
          ),
        ),
      ),
    );
  }
}

// ── Badge ─────────────────────────────────────────────────────────────────────

class _Badge extends StatelessWidget {
  final String    label;
  final Color     accent;
  final AppColors c;
  const _Badge({required this.label, required this.accent, required this.c});

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(
        color:        accent.withOpacity(0.11),
        borderRadius: BorderRadius.circular(20),
      ),
      child: Text(
        label,
        style: TextStyle(
          fontSize:   11,
          fontWeight: FontWeight.w600,
          color:      c.badgeTextFor(accent),
          height:     1.2,
        ),
      ),
    );
  }
}
