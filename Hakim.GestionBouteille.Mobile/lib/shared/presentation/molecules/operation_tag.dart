import 'package:flutter/material.dart';
import '../atoms/app_badge.dart';
import '../../../core/utils/operation_helper.dart';

class OperationTag extends StatelessWidget {
  final int command;

  const OperationTag({super.key, required this.command});

  BadgeStatus get _status => switch (command) {
    1 => BadgeStatus.info,
    2 => BadgeStatus.active,
    3 => BadgeStatus.warning,
    4 => BadgeStatus.error,
    5 => BadgeStatus.neutral,
    _ => BadgeStatus.neutral,
  };

  @override
  Widget build(BuildContext context) {
    return AppBadge(
      label:  OperationHelper.commandToName(command),
      status: _status,
    );
  }
}
