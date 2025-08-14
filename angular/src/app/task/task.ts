import { Component } from '@angular/core';
import { TaskService } from '../services/task';
import { map, Observable } from 'rxjs';
import { AsyncPipe, CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
	selector: 'app-task',
	standalone: true,
	templateUrl: './task.html',
	styleUrls: ['./task.scss'],
	imports: [AsyncPipe, CommonModule, FormsModule, HttpClientModule],
	providers: [TaskService]
})
export class TaskComponent {

	tasks$: Observable<any[]>;
	filteredTasks$: Observable<any[]>;
	taskName = '';
	taskDescription = '';
	taskCompleted = false;
	searchQuery = '';

	constructor(
		private taskService: TaskService
	) {
		this.tasks$ = this.taskService.getTasks();
		this.filteredTasks$ = this.tasks$
			.pipe(map((tasks: any[]) => tasks
				.filter((task: any) => task.name.toLowerCase().includes(this.searchQuery.toLowerCase()))
			));

	}

	addTask(): void {
		if (this.taskName.trim() && this.taskDescription.trim()) {
			const newTask = {
				name: this.taskName,
				description: this.taskDescription,
				isCompleted: this.taskCompleted
			};

			this.taskService
				.addTask(newTask)
				.subscribe(() => {
					this.resetForm();
					this.tasks$ = this.taskService.getTasks();
					this.onSearchQueryChange();
				});
		}
	}

	onSearchQueryChange() {
		this.filteredTasks$ = this.tasks$.pipe(
			map(tasks =>
				tasks.filter(task =>
					task.name.toLowerCase().includes(this.searchQuery.toLowerCase())
				)
			)
		);
	}

	resetForm(): void {
		this.taskName = '';
		this.taskDescription = '';
		this.taskCompleted = false;
	}
}
