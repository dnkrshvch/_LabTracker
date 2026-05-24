#define _CRT_SECURE_NO_WARNINGS
#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <conio.h>
#include <string.h>

#define N 50
#define M 20


void ClearConsole() {
	printf("\nPress any key to continue...\n");
	_getch();
	system("cls");
}

void CheckInput(int* input) {
	while (true) {
		if (scanf("%d", input) != 1 || *input < 0) {
			printf("Invalid input! Enter a number >= 0. \nRepeat: ");
			int trash;
			while ((trash = getchar()) != '\n' && trash != EOF) {}
		}
		else break;
	}
}

struct tree
{
	int key;
	char* FIO; // информационное поле
	char* PassData; // информационное поле
	int count; // число встреч инф. поля в бинарном дереве
	tree* leftMinEl, * rightMaxEl; // указатель на левое и правое поддерево
};

tree* CreatedTree(tree* root) {
	if (root) {
		printf("The binary tree has already been created.");
		return root;
	}
	root = (tree*)calloc(1, sizeof(tree));

	if (!root) {
		printf("No memory\n");
		_getch();
		return NULL;
	}
	root->FIO = (char*)calloc(N, sizeof(char));
	root->PassData = (char*)calloc(M, sizeof(char));
	if (!root->FIO || !root->PassData) {
		printf("No memory for string\n");
		free(root);
		return NULL;
	}

	printf("Enter key: ");
	CheckInput(&root->key);
	getchar();

	printf("Enter FIO: ");
	fgets(root->FIO, N, stdin);
	root->FIO[strcspn(root->FIO, "\n")] = '\0';

	printf("Enter passport data: ");
	fgets(root->PassData, M, stdin);
	root->PassData[strcspn(root->PassData, "\n")] = '\0';

	root->count = 1;

	root->leftMinEl = root->rightMaxEl = NULL;

	return root;
}
tree* AddNode(tree* root) {
	tree* node = (tree*)calloc(1, sizeof(tree));
	node->FIO = (char*)calloc(N, sizeof(char));
	node->PassData = (char*)calloc(M, sizeof(char));

	printf("Enter key: "); CheckInput(&node->key); getchar();
	printf("Enter FIO: "); fgets(node->FIO, N, stdin); node->FIO[strcspn(node->FIO, "\n")] = '\0';
	printf("Enter passport data: "); fgets(node->PassData, M, stdin); node->PassData[strcspn(node->PassData, "\n")] = '\0';

	node->leftMinEl = node->rightMaxEl = NULL;
	node->count = 1;

	if (!root) return node; // если дерева нет — новый узел - корерь

	tree* p = root;
	tree* parent = NULL;
	while (p) {
		parent = p;
		if (node->key < p->key)
			p = p->leftMinEl;
		else
			p = p->rightMaxEl;
	}
	if (node->key < parent->key)
		parent->leftMinEl = node;
	else
		parent->rightMaxEl = node;

	return root;
}
void PrintTree(tree* root) {
	if (!root) return;
	PrintTree(root->leftMinEl);
	printf("Key: %d, FIO: %s, passport data: %s\n", root->key, root->FIO, root->PassData);
	PrintTree(root->rightMaxEl);
}

tree* FindNode(tree* root, int key) {
	while (root) {
		if (key == root->key)
			return root;
		else if (key < root->key)
			root = root->leftMinEl;
		else
			root = root->rightMaxEl;
	}
	return NULL;
}

tree* DeleteNode(tree* root, int key) {
	if (!root) return NULL;

	if (key < root->key)
		root->leftMinEl = DeleteNode(root->leftMinEl, key);
	else if (key > root->key)
		root->rightMaxEl = DeleteNode(root->rightMaxEl, key);
	else {
		if (!root->leftMinEl) {
			tree* temp = root->rightMaxEl;
			free(root->FIO);
			free(root->PassData);
			free(root);
			return temp;
		}
		else if (!root->rightMaxEl) {
			tree* temp = root->leftMinEl;
			free(root->FIO);
			free(root->PassData);
			free(root);
			return temp;
		}
		else {
			tree* temp = root->rightMaxEl;
			while (temp->leftMinEl) temp = temp->leftMinEl; // минимальный узел правого поддерева
			root->key = temp->key;
			free(root->FIO);
			free(root->PassData);
			root->FIO = _strdup(temp->FIO);
			root->PassData = _strdup(temp->PassData);
			root->rightMaxEl = DeleteNode(root->rightMaxEl, temp->key);
		}
	}
	return root;
}

int CountSingleChild(tree* root) {
	if (!root) {
		return 0;
	}
	int count = 0;

	if ((root->leftMinEl && !root->rightMaxEl) || (!root->leftMinEl && root->rightMaxEl)) {
		count = 1;
		printf("Node with one child: Key=%d, FIO=%s\n", root->key, root->FIO);
	}

	return count + CountSingleChild(root->leftMinEl) + CountSingleChild(root->rightMaxEl);
}

int main() {
	tree* treeRoot;
	treeRoot = NULL; // адрес корня бинарного дерева

	while (true) {
		printf("menu:\n");
		printf("1. Create tree\n");
		printf("2. Add new node\n");
		printf("3. Find node\n");
		printf("4. Delete node\n");
		printf("5. View all nodes\n");
		printf("6. The number of nodes in the tree that have only one descendant\n"); //Определить число узлов в дереве, имеющих только одного потомка
		printf("0. Exit\n");
		printf("Choose number: ");

		int input;
		/*CheckInput(&input);*/
		scanf("%d", &input);
		switch (input) {
		case 1:
			treeRoot = CreatedTree(treeRoot);
			break;
		case 2:
			treeRoot = AddNode(treeRoot);
			break;
		case 3: {
			printf("Enter key to find: ");
			int key; CheckInput(&key);
			tree* found = FindNode(treeRoot, key);
			if (found)
				printf("Found: Key: %d, FIO: %s, passport data: %s\n", found->key, found->FIO, found->PassData);
			else
				printf("Node not found!\n");
			break;
		}
		case 4:
			printf("Enter key to delete: ");
			int key; CheckInput(&key);
			treeRoot = DeleteNode(treeRoot, key);
			break;
		case 5:
			PrintTree(treeRoot);
			break;
		case 6: 
			CountSingleChild(treeRoot);
			break;
		case 0: return 0;

		default: printf("Invalid choice\n");
		}

		ClearConsole();
	}
}