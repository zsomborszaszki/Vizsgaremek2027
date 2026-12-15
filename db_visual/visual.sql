START TRANSACTION;

CREATE DATABASE IF NOT EXISTS TeamPerformance;

CREATE TABLE `role` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL
);

CREATE TABLE `user` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `firstname` VARCHAR(255) NOT NULL,
  `lastname` VARCHAR(255) NOT NULL,
  `email` VARCHAR(255) NOT NULL UNIQUE,
  `is_email_verified` BOOLEAN NULL,
  `email_verification_token` VARCHAR(255) NULL UNIQUE,
  `password_reset_token` VARCHAR(255) NULL UNIQUE,
  `email_verification_expires_at` DATETIME NULL,
  `password_reset_expires_at` DATETIME NULL,
  `password_hash` VARCHAR(255) NOT NULL,
  `profile_pic` INTEGER NULL,
  `telephone_number` VARCHAR(255) NULL,
  `created_at` DATETIME NULL
);

CREATE TABLE `leagues` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `age_group` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `sport` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `positions` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE,
  `sport_id` INTEGER NULL
);

CREATE TABLE `team_status` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `team` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE,
  `short_name` VARCHAR(255) NULL,
  `email` VARCHAR(255) NULL UNIQUE,
  `city` VARCHAR(255) NULL,
  `age_group_id` INTEGER NULL,
  `sport_id` INTEGER NULL,
  `created_at` DATETIME NULL,
  `team_status_id` INTEGER NULL
);

CREATE TABLE `team_league` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `leagues_id` INTEGER NULL,
  `season` VARCHAR(255) NULL,
  `team_id` INTEGER NULL,
  UNIQUE (`team_id`, `leagues_id`, `season`)
);

CREATE TABLE `user__team__role` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `role_id` INTEGER NULL,
  `user_id` INTEGER NULL,
  `team_id` INTEGER NULL,
  UNIQUE (`user_id`, `team_id`, `role_id`)
);

CREATE TABLE `invitation_status` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `team_invitations` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_id` INTEGER NULL,
  `invitation_token` VARCHAR(255) NULL UNIQUE,
  `user_id` INTEGER NULL,
  `role_id` INTEGER NULL,
  `invited_by_user_id` INTEGER NULL,
  `invitation_status_id` INTEGER NULL,
  `created_at` DATETIME NULL
);

CREATE TABLE `players` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `firstname` VARCHAR(255) NULL,
  `lastname` VARCHAR(255) NULL,
  `birth_date` DATE NULL,
  `profile_pic` VARCHAR(255) NULL,
  `email` VARCHAR(255) NULL UNIQUE,
  `telephone_number` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `team_players` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_id` INTEGER NULL,
  `players_id` INTEGER NULL,
  `positions_id` INTEGER NULL,
  `shirt_number` INTEGER NULL,
  UNIQUE (`team_id`, `players_id`),
  UNIQUE (`team_id`, `shirt_number`)
);

CREATE TABLE `exercise_tools` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `exercise_categories` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `exercise_dictionary` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE,
  `exercise_categories_id` INTEGER NULL,
  `description` VARCHAR(255) NULL,
  `min_players` INTEGER NULL,
  `field_size` FLOAT NULL,
  `team_id` INTEGER NULL
);

CREATE TABLE `exercise` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `excercise_dictionary_id` INTEGER NULL,
  `exercise_tools_id` INTEGER NULL,
  `description` VARCHAR(255) NULL,
  `repetition` INTEGER NULL,
  `sets` INTEGER NULL,
  `duration` INTEGER NULL,
  `intensity` INTEGER NULL
);

CREATE TABLE `exercise_favorites` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `user_id` INTEGER NULL,
  `team_id` INTEGER NULL,
  `exercise_id` INTEGER NULL,
  UNIQUE (`user_id`, `team_id`, `exercise_id`)
);

CREATE TABLE `appaered_status` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `event_status` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `training_type` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `training` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` INTEGER NULL,
  `team_id` INTEGER NULL,
  `start_datetime` DATETIME NULL,
  `length` INTEGER NULL,
  `end_datetime` DATETIME NULL,
  `location` VARCHAR(255) NULL,
  `description` VARCHAR(255) NULL,
  `event_status_id` INTEGER NULL,
  `training_type_id` INTEGER NULL
);

CREATE TABLE `training_attendance` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_players_id` INTEGER NULL,
  `training_id` INTEGER NULL,
  `appaered_status_id` INTEGER NULL,
  UNIQUE (`team_players_id`, `training_id`)
);

CREATE TABLE `individual_trainings` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL,
  `description` VARCHAR(255) NULL,
  `token_hash` VARCHAR(255) NULL UNIQUE,
  `note` VARCHAR(255) NULL,
  `status` VARCHAR(255) NULL,
  `team_players_id` INTEGER NULL,
  `training_type_id` INTEGER NULL,
  `created_at` DATETIME NULL,
  `deadline` DATETIME NULL
);

CREATE TABLE `training__exercise` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `excercise_id` INTEGER NULL,
  `is_excercise_finished` BOOLEAN NULL,
  `training_id` INTEGER NULL,
  `individual_trainings_id` INTEGER NULL,
  `order` INTEGER NULL
);

CREATE TABLE `match_event_list` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `formation` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` INTEGER NULL UNIQUE
);

CREATE TABLE `formation_positions` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `formation_id` INTEGER NULL,
  `positions_id` INTEGER NULL,
  UNIQUE (`formation_id`, `positions_id`)
);

CREATE TABLE `result` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `match` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_leagues_id` INTEGER NULL,
  `team_id` INTEGER NULL,
  `time` TIME NULL,
  `date` DATE NULL,
  `location` VARCHAR(255) NULL,
  `description` VARCHAR(255) NULL,
  `opponent_team` VARCHAR(255) NULL,
  `event_status_id` INTEGER NULL,
  `result_id` INTEGER NULL,
  `is_home` BOOLEAN NULL,
  `own_goal_count` INTEGER NULL,
  `opponent_goal_count` INTEGER NULL,
  `formation_id` INTEGER NULL
);

CREATE TABLE `match_lineup` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_players_id` INTEGER NULL,
  `match_id` INTEGER NULL,
  `is_starter` BOOLEAN NULL,
  `formation_positions_id` INTEGER NULL,
  UNIQUE (`team_players_id`, `match_id`),
  UNIQUE (`match_id`, `formation_positions_id`)
);

CREATE TABLE `match__match_event_list` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `match_id` INTEGER NULL,
  `match_event_list_id` INTEGER NULL,
  `minute` INTEGER NULL,
  `side` VARCHAR(255) NULL,
  `primary_match_lineup_id` INTEGER NULL,
  `secondary_match_lineup_id` INTEGER NULL
);

CREATE TABLE `match_players_periods` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `event_time` INTEGER NULL,
  `match_event_list_id` INTEGER NULL,
  `match__match_event_list_id` INTEGER NULL
);

CREATE TABLE `calendar_event_list` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `team_special_events` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE,
  `description` VARCHAR(255) NULL,
  `date` DATE NULL,
  `team_id` INTEGER NULL,
  `location` VARCHAR(255) NULL
);

CREATE TABLE `calendar` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL,
  `date` DATETIME NULL,
  `match_id` INTEGER NULL UNIQUE,
  `training_id` INTEGER NULL UNIQUE,
  `team_special_events_id` INTEGER NULL UNIQUE,
  `calendar_event_list_id` INTEGER NULL
);

CREATE TABLE `calendar_status` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `name` VARCHAR(255) NULL UNIQUE
);

CREATE TABLE `calendar_export` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `calendar_status_id` INTEGER NULL,
  `created_at` DATETIME NULL
);

CREATE TABLE `calendar_export_event` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `calendar_export_id` INTEGER NULL,
  `calendar_id` INTEGER NULL
);

CREATE TABLE `calendar_export_recipients` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `calendar_export_id` INTEGER NULL,
  `team_players_id` INTEGER NULL
);

CREATE TABLE `team_monthly_stats` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_id` INTEGER NULL,
  `date` DATETIME NULL,
  `match_count` INTEGER NULL,
  `win_count` INTEGER NULL,
  `loss_count` INTEGER NULL,
  `draw_count` INTEGER NULL,
  `conceded_goal_count` INTEGER NULL,
  `goal_count` INTEGER NULL,
  `training_count` INTEGER NULL,
  `training_avg_appaerence` INTEGER NULL,
  UNIQUE (`team_id`, `date`)
);

CREATE TABLE `players_monthly_stats` (
  `id` INTEGER NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `team_players_id` INTEGER NULL,
  `date` DATETIME NULL,
  `match_played_count` INTEGER NULL,
  `played_minutes` INTEGER NULL,
  `goal_count` INTEGER NULL,
  `yellow_card_count` INTEGER NULL,
  `red_card_count` INTEGER NULL,
  `training_appaerence` INTEGER NULL,
  `physical_load` INTEGER NULL,
  UNIQUE (`team_players_id`, `date`)
);

ALTER TABLE `players_monthly_stats` ADD CONSTRAINT `fk_team_players_players_monthly_stats` FOREIGN KEY (`team_players_id`) REFERENCES `team_players` (`id`);

ALTER TABLE `team_monthly_stats` ADD CONSTRAINT `fk_team_team_monthly_stats` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `calendar_export_recipients` ADD CONSTRAINT `fk_team_players_calendar_export_recipients` FOREIGN KEY (`team_players_id`) REFERENCES `team_players` (`id`);

ALTER TABLE `calendar_export_recipients` ADD CONSTRAINT `fk_calendar_export_calendar_export_recipients` FOREIGN KEY (`calendar_export_id`) REFERENCES `calendar_export` (`id`);

ALTER TABLE `calendar_export_event` ADD CONSTRAINT `fk_calendar_calendar_export_event` FOREIGN KEY (`calendar_id`) REFERENCES `calendar` (`id`);

ALTER TABLE `calendar_export_event` ADD CONSTRAINT `fk_calendar_export_calendar_export_event` FOREIGN KEY (`calendar_export_id`) REFERENCES `calendar_export` (`id`);

ALTER TABLE `calendar_export` ADD CONSTRAINT `fk_calendar_status_calendar_export` FOREIGN KEY (`calendar_status_id`) REFERENCES `calendar_status` (`id`);

ALTER TABLE `calendar` ADD CONSTRAINT `fk_calendar_event_list_calendar` FOREIGN KEY (`calendar_event_list_id`) REFERENCES `calendar_event_list` (`id`);

ALTER TABLE `calendar` ADD CONSTRAINT `fk_team_special_events_calendar` FOREIGN KEY (`team_special_events_id`) REFERENCES `team_special_events` (`id`);

ALTER TABLE `calendar` ADD CONSTRAINT `fk_training_calendar` FOREIGN KEY (`training_id`) REFERENCES `training` (`id`);

ALTER TABLE `calendar` ADD CONSTRAINT `fk_match_calendar` FOREIGN KEY (`match_id`) REFERENCES `match` (`id`);

ALTER TABLE `team_special_events` ADD CONSTRAINT `fk_team_team_special_events` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `match_players_periods` ADD CONSTRAINT `fk_match__match_event_list_match_players_periods` FOREIGN KEY (`match__match_event_list_id`) REFERENCES `match__match_event_list` (`id`);

ALTER TABLE `match_players_periods` ADD CONSTRAINT `fk_match_event_list_match_players_periods` FOREIGN KEY (`match_event_list_id`) REFERENCES `match_event_list` (`id`);

ALTER TABLE `match__match_event_list` ADD CONSTRAINT `fk_match_lineup_match__match_event_list_secondary` FOREIGN KEY (`secondary_match_lineup_id`) REFERENCES `match_lineup` (`id`);

ALTER TABLE `match__match_event_list` ADD CONSTRAINT `fk_match_lineup_match__match_event_list_primary` FOREIGN KEY (`primary_match_lineup_id`) REFERENCES `match_lineup` (`id`);

ALTER TABLE `match__match_event_list` ADD CONSTRAINT `fk_match_event_list_match__match_event_list` FOREIGN KEY (`match_event_list_id`) REFERENCES `match_event_list` (`id`);

ALTER TABLE `match__match_event_list` ADD CONSTRAINT `fk_match_match__match_event_list` FOREIGN KEY (`match_id`) REFERENCES `match` (`id`);

ALTER TABLE `match_lineup` ADD CONSTRAINT `fk_formation_positions_match_lineup` FOREIGN KEY (`formation_positions_id`) REFERENCES `formation_positions` (`id`);

ALTER TABLE `match_lineup` ADD CONSTRAINT `fk_match_match_lineup` FOREIGN KEY (`match_id`) REFERENCES `match` (`id`);

ALTER TABLE `match_lineup` ADD CONSTRAINT `fk_team_players_match_lineup` FOREIGN KEY (`team_players_id`) REFERENCES `team_players` (`id`);

ALTER TABLE `match` ADD CONSTRAINT `fk_formation_match` FOREIGN KEY (`formation_id`) REFERENCES `formation` (`id`);

ALTER TABLE `match` ADD CONSTRAINT `fk_result_match` FOREIGN KEY (`result_id`) REFERENCES `result` (`id`);

ALTER TABLE `match` ADD CONSTRAINT `fk_event_status_match` FOREIGN KEY (`event_status_id`) REFERENCES `event_status` (`id`);

ALTER TABLE `match` ADD CONSTRAINT `fk_team_match` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `match` ADD CONSTRAINT `fk_team_league_match` FOREIGN KEY (`team_leagues_id`) REFERENCES `team_league` (`id`);

ALTER TABLE `formation_positions` ADD CONSTRAINT `fk_positions_formation_positions` FOREIGN KEY (`positions_id`) REFERENCES `positions` (`id`);

ALTER TABLE `formation_positions` ADD CONSTRAINT `fk_formation_formation_positions` FOREIGN KEY (`formation_id`) REFERENCES `formation` (`id`);

ALTER TABLE `training__exercise` ADD CONSTRAINT `fk_individual_trainings_training__exercise` FOREIGN KEY (`individual_trainings_id`) REFERENCES `individual_trainings` (`id`);

ALTER TABLE `training__exercise` ADD CONSTRAINT `fk_training_training__exercise` FOREIGN KEY (`training_id`) REFERENCES `training` (`id`);

ALTER TABLE `training__exercise` ADD CONSTRAINT `fk_exercise_training__exercise` FOREIGN KEY (`excercise_id`) REFERENCES `exercise` (`id`);

ALTER TABLE `individual_trainings` ADD CONSTRAINT `fk_training_type_individual_trainings` FOREIGN KEY (`training_type_id`) REFERENCES `training_type` (`id`);

ALTER TABLE `individual_trainings` ADD CONSTRAINT `fk_team_players_individual_trainings` FOREIGN KEY (`team_players_id`) REFERENCES `team_players` (`id`);

ALTER TABLE `training_attendance` ADD CONSTRAINT `fk_appaered_status_training_attendance` FOREIGN KEY (`appaered_status_id`) REFERENCES `appaered_status` (`id`);

ALTER TABLE `training_attendance` ADD CONSTRAINT `fk_training_training_attendance` FOREIGN KEY (`training_id`) REFERENCES `training` (`id`);

ALTER TABLE `training_attendance` ADD CONSTRAINT `fk_team_players_training_attendance` FOREIGN KEY (`team_players_id`) REFERENCES `team_players` (`id`);

ALTER TABLE `training` ADD CONSTRAINT `fk_training_type_training` FOREIGN KEY (`training_type_id`) REFERENCES `training_type` (`id`);

ALTER TABLE `training` ADD CONSTRAINT `fk_event_status_training` FOREIGN KEY (`event_status_id`) REFERENCES `event_status` (`id`);

ALTER TABLE `training` ADD CONSTRAINT `fk_team_training` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `exercise_favorites` ADD CONSTRAINT `fk_exercise_exercise_favorites` FOREIGN KEY (`exercise_id`) REFERENCES `exercise` (`id`);

ALTER TABLE `exercise_favorites` ADD CONSTRAINT `fk_team_exercise_favorites` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `exercise_favorites` ADD CONSTRAINT `fk_user_exercise_favorites` FOREIGN KEY (`user_id`) REFERENCES `user` (`id`);

ALTER TABLE `exercise` ADD CONSTRAINT `fk_exercise_tools_exercise` FOREIGN KEY (`exercise_tools_id`) REFERENCES `exercise_tools` (`id`);

ALTER TABLE `exercise` ADD CONSTRAINT `fk_exercise_dictionary_exercise` FOREIGN KEY (`excercise_dictionary_id`) REFERENCES `exercise_dictionary` (`id`);

ALTER TABLE `exercise_dictionary` ADD CONSTRAINT `fk_team_exercise_dictionary` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `exercise_dictionary` ADD CONSTRAINT `fk_exercise_categories_exercise_dictionary` FOREIGN KEY (`exercise_categories_id`) REFERENCES `exercise_categories` (`id`);

ALTER TABLE `team_players` ADD CONSTRAINT `fk_positions_team_players` FOREIGN KEY (`positions_id`) REFERENCES `positions` (`id`);

ALTER TABLE `team_players` ADD CONSTRAINT `fk_players_team_players` FOREIGN KEY (`players_id`) REFERENCES `players` (`id`);

ALTER TABLE `team_players` ADD CONSTRAINT `fk_team_team_players` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `team_invitations` ADD CONSTRAINT `fk_invitation_status_team_invitations` FOREIGN KEY (`invitation_status_id`) REFERENCES `invitation_status` (`id`);

ALTER TABLE `team_invitations` ADD CONSTRAINT `fk_user_team_invitations_invited_by` FOREIGN KEY (`invited_by_user_id`) REFERENCES `user` (`id`);

ALTER TABLE `team_invitations` ADD CONSTRAINT `fk_role_team_invitations` FOREIGN KEY (`role_id`) REFERENCES `role` (`id`);

ALTER TABLE `team_invitations` ADD CONSTRAINT `fk_user_team_invitations` FOREIGN KEY (`user_id`) REFERENCES `user` (`id`);

ALTER TABLE `team_invitations` ADD CONSTRAINT `fk_team_team_invitations` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `positions` ADD CONSTRAINT `fk_sport_positions` FOREIGN KEY (`sport_id`) REFERENCES `sport` (`id`);

ALTER TABLE `team` ADD CONSTRAINT `fk_team_status_team` FOREIGN KEY (`team_status_id`) REFERENCES `team_status` (`id`);

ALTER TABLE `team` ADD CONSTRAINT `fk_sport_team` FOREIGN KEY (`sport_id`) REFERENCES `sport` (`id`);

ALTER TABLE `team` ADD CONSTRAINT `fk_age_group_team` FOREIGN KEY (`age_group_id`) REFERENCES `age_group` (`id`);

ALTER TABLE `team_league` ADD CONSTRAINT `fk_team_team_league` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `team_league` ADD CONSTRAINT `fk_leagues_team_league` FOREIGN KEY (`leagues_id`) REFERENCES `leagues` (`id`);

ALTER TABLE `user__team__role` ADD CONSTRAINT `fk_team_user__team__role` FOREIGN KEY (`team_id`) REFERENCES `team` (`id`);

ALTER TABLE `user__team__role` ADD CONSTRAINT `fk_user_user__team__role` FOREIGN KEY (`user_id`) REFERENCES `user` (`id`);

ALTER TABLE `user__team__role` ADD CONSTRAINT `fk_role_user__team__role` FOREIGN KEY (`role_id`) REFERENCES `role` (`id`);

COMMIT;